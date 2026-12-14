using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Student;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Student;

/// <summary>
/// ADO.NET repository for starting/resuming exams, saving/deleting answers, submitting, and grading.
/// </summary>
public sealed class StudentExamsRepository : IStudentExamsRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StudentExamsRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<StudentExamSessionDataset>> StartOrResumeExamAsync(
        int studentId, int examId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        var student = await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId, cancellationToken);
        if (student is null)
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified student does not exist.");
        }

        var exam = (await StudentRepositoryHelpers.GetExamsAsync(connection, examId, null, cancellationToken)).FirstOrDefault();
        if (exam is null)
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified exam does not exist.");
        }

        return await StartOrResumeInternalAsync(connection, student, exam, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<StudentExamSessionDataset>> EnterExamByCourseAsync(
        int? studentId, string studentName, int courseId, int? examId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        Models.Entities.Student? student;
        if (studentId.HasValue)
        {
            student = await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId.Value, cancellationToken);
            if (student is null || !string.Equals(student.StudentName.Trim(), studentName, StringComparison.OrdinalIgnoreCase))
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(
                    StudentQueryStatus.NotFound, "Invalid Student ID or name.");
            }
        }
        else
        {
            var allStudents = await StudentRepositoryHelpers.GetAllStudentsAsync(connection, cancellationToken);
            var matches = allStudents
                .Where(s => string.Equals(s.StudentName.Trim(), studentName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(
                    StudentQueryStatus.NotFound, "Student with the specified name was not found.");
            }

            if (matches.Count > 1)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(
                    StudentQueryStatus.Conflict, "Multiple students match this name. Please provide studentId.");
            }

            student = matches[0];
        }

        var course = await StudentRepositoryHelpers.GetCourseByIdAsync(connection, courseId, cancellationToken);
        if (course is null)
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified course does not exist.");
        }

        if (!await StudentRepositoryHelpers.IsStudentEnrolledAsync(connection, student.StudentID, courseId, cancellationToken))
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.Forbidden, "Student is not enrolled in the specified course.");
        }

        var courseExams = await StudentRepositoryHelpers.GetExamsAsync(connection, null, courseId, cancellationToken);
        if (courseExams.Count == 0)
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.NotFound, "No exams are available for the specified course.");
        }

        StudentRepositoryHelpers.ExamHeaderRecord? selectedExam;
        if (examId.HasValue)
        {
            selectedExam = courseExams.FirstOrDefault(e => e.ExamID == examId.Value);
            if (selectedExam is null)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(
                    StudentQueryStatus.NotFound, "The specified exam does not exist in this course.");
            }
        }
        else
        {
            var questionCounts = await StudentRepositoryHelpers.GetQuestionCountsByExamAsync(connection, cancellationToken);
            var attempts = (await StudentRepositoryHelpers.GetStudentExamRowsAsync(connection, student.StudentID, null, cancellationToken))
                .ToDictionary(a => a.ExamID);

            var validExams = courseExams
                .Where(e => questionCounts.GetValueOrDefault(e.ExamID, 0) > 0)
                .OrderBy(e => e.ExamID)
                .ToList();

            if (validExams.Count == 0)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(
                    StudentQueryStatus.Conflict, "No exams with questions are available in this course.");
            }

            // Prefer an active (unsubmitted and unexpired) in-progress attempt, otherwise the first unstarted exam.
            selectedExam = validExams.FirstOrDefault(e =>
                attempts.TryGetValue(e.ExamID, out var a) &&
                !a.SubmitTime.HasValue &&
                DateTime.Now <= a.StartTime.AddMinutes(e.Duration));

            selectedExam ??= validExams.FirstOrDefault(e => !attempts.ContainsKey(e.ExamID));

            if (selectedExam is null)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(
                    StudentQueryStatus.Conflict, "All available exams in this course have already been submitted or expired.");
            }
        }

        return await StartOrResumeInternalAsync(connection, student, selectedExam, cancellationToken);
    }

    private static async Task<StudentQueryResult<StudentExamSessionDataset>> StartOrResumeInternalAsync(
        SqlConnection connection,
        Models.Entities.Student student,
        StudentRepositoryHelpers.ExamHeaderRecord exam,
        CancellationToken cancellationToken)
    {
        if (!await StudentRepositoryHelpers.IsStudentEnrolledAsync(connection, student.StudentID, exam.CourseID, cancellationToken))
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.Forbidden, "Student is not enrolled in this exam's course.");
        }

        var reportQuestions = await StudentRepositoryHelpers.GetReportExamQuestionsAsync(connection, exam.ExamID, cancellationToken);
        if (reportQuestions.Count == 0)
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.Conflict, "Exam has no questions.");
        }

        var existingAttempt = (await StudentRepositoryHelpers.GetStudentExamRowsAsync(
            connection, student.StudentID, exam.ExamID, cancellationToken)).FirstOrDefault();

        bool isResumed = false;

        if (existingAttempt is null)
        {
            try
            {
                await using var insertCmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Insert");
                insertCmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = student.StudentID });
                insertCmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = exam.ExamID });
                insertCmd.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.DateTime) { Value = DBNull.Value });
                await insertCmd.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (SqlException ex) when (ex.Number == 50601)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(StudentQueryStatus.NotFound, "Student does not exist.");
            }
            catch (SqlException ex) when (ex.Number == 50602)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(StudentQueryStatus.NotFound, "Exam does not exist.");
            }
            catch (SqlException ex) when (ex.Number == 50603)
            {
                return StudentQueryResult<StudentExamSessionDataset>.Failure(StudentQueryStatus.Forbidden, "Student is not enrolled in the exam course.");
            }
            catch (SqlException ex) when (ex.Number == 50604)
            {
                isResumed = true;
            }

            existingAttempt = (await StudentRepositoryHelpers.GetStudentExamRowsAsync(
                connection, student.StudentID, exam.ExamID, cancellationToken)).FirstOrDefault()
                ?? throw new InvalidOperationException($"Failed to read started attempt for StudentID {student.StudentID}, ExamID {exam.ExamID}.");
        }
        else
        {
            isResumed = true;
        }

        if (existingAttempt.SubmitTime.HasValue)
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.Conflict, "Exam has already been submitted.");
        }

        var expiresAt = existingAttempt.StartTime.AddMinutes(exam.Duration);
        if (DateTime.Now > expiresAt)
        {
            return StudentQueryResult<StudentExamSessionDataset>.Failure(
                StudentQueryStatus.Conflict, "Exam duration has expired.");
        }

        var savedAnswers = isResumed
            ? await StudentRepositoryHelpers.GetStudentExamQuestionRowsAsync(connection, student.StudentID, exam.ExamID, cancellationToken)
            : [];

        var questions = reportQuestions.Select(q =>
        {
            savedAnswers.TryGetValue(q.QuestionID, out var saved);
            return new StudentExamQuestionItem
            {
                QuestionNumber = q.QuestionNumber,
                QuestionID = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = q.QuestionType,
                StudentAnswer = saved.StudentAnswer,
                ModelAnswer = null, // Never return model answers while taking an exam.
                Grade = null,
                Choices = q.Choices
            };
        }).ToList();

        return StudentQueryResult<StudentExamSessionDataset>.Success(new StudentExamSessionDataset
        {
            Attempt = new StudentExamAttemptHeader
            {
                StudentID = student.StudentID,
                StudentName = student.StudentName,
                ExamID = exam.ExamID,
                ExamTitle = exam.Title,
                CourseID = exam.CourseID,
                CourseName = exam.CourseName,
                ExamDate = exam.ExamDate,
                Duration = exam.Duration,
                StartTime = existingAttempt.StartTime,
                SubmitTime = existingAttempt.SubmitTime,
                Score = existingAttempt.Score
            },
            IsResumed = isResumed,
            Questions = questions
        });
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<string?>> SaveAnswerAsync(
        int studentId, int examId, int questionId, string? studentAnswer, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        var existingRows = await StudentRepositoryHelpers.GetStudentExamQuestionRowsAsync(
            connection, studentId, examId, cancellationToken);

        try
        {
            if (existingRows.ContainsKey(questionId))
            {
                await ExecuteSaveAnswerProcedureAsync(
                    connection, "dbo.sp_Student_Exam_Question_Update",
                    studentId, examId, questionId, studentAnswer, cancellationToken);
            }
            else
            {
                try
                {
                    await ExecuteSaveAnswerProcedureAsync(
                        connection, "dbo.sp_Student_Exam_Question_Insert",
                        studentId, examId, questionId, studentAnswer, cancellationToken);
                }
                catch (SqlException ex) when (ex.Number == 50706)
                {
                    await ExecuteSaveAnswerProcedureAsync(
                        connection, "dbo.sp_Student_Exam_Question_Update",
                        studentId, examId, questionId, studentAnswer, cancellationToken);
                }
            }

            return StudentQueryResult<string?>.Success(studentAnswer);
        }
        catch (SqlException ex) when (IsKnownAnswerSqlError(ex.Number))
        {
            return MapAnswerSqlError<string?>(ex);
        }
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<bool>> DeleteAnswerAsync(
        int studentId, int examId, int questionId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var cmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Question_Delete");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = questionId });

        try
        {
            await cmd.ExecuteNonQueryAsync(cancellationToken);
            return StudentQueryResult<bool>.Success(true);
        }
        catch (SqlException ex) when (IsKnownAnswerSqlError(ex.Number))
        {
            return MapAnswerSqlError<bool>(ex);
        }
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<StudentExamSubmissionSummary>> SubmitExamAsync(
        int studentId, int examId, string answersJson, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        DateTime submitTime;
        try
        {
            await using var submitCmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Submit_Exam_Answers");
            submitCmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
            submitCmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
            submitCmd.Parameters.Add(new SqlParameter("@Answers", SqlDbType.NVarChar, -1) { Value = answersJson });

            await using var reader = await submitCmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                throw new InvalidOperationException("sp_Submit_Exam_Answers did not return a confirmation row.");
            }

            submitTime = reader.GetDateTime(reader.GetOrdinal("SubmitTime"));
        }
        catch (SqlException ex) when (IsKnownSubmitSqlError(ex.Number))
        {
            return MapSubmitSqlError<StudentExamSubmissionSummary>(ex);
        }

        // Immediately run sp_Exam_Correction to grade all answers and compute the final score.
        try
        {
            var corrected = await ExecuteCorrectionAsync(connection, studentId, examId, cancellationToken);
            corrected.SubmitTime = submitTime;
            return StudentQueryResult<StudentExamSubmissionSummary>.Success(corrected);
        }
        catch (SqlException ex) when (IsKnownCorrectionSqlError(ex.Number))
        {
            return MapCorrectionSqlError<StudentExamSubmissionSummary>(ex);
        }
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<StudentExamSubmissionSummary>> CorrectExamAsync(
        int studentId, int examId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        try
        {
            var corrected = await ExecuteCorrectionAsync(connection, studentId, examId, cancellationToken);
            var attempt = (await StudentRepositoryHelpers.GetStudentExamRowsAsync(
                connection, studentId, examId, cancellationToken)).FirstOrDefault();
            corrected.SubmitTime = attempt?.SubmitTime;
            return StudentQueryResult<StudentExamSubmissionSummary>.Success(corrected);
        }
        catch (SqlException ex) when (IsKnownCorrectionSqlError(ex.Number))
        {
            return MapCorrectionSqlError<StudentExamSubmissionSummary>(ex);
        }
    }

    private static async Task ExecuteSaveAnswerProcedureAsync(
        SqlConnection connection, string procName,
        int studentId, int examId, int questionId, string? studentAnswer,
        CancellationToken cancellationToken)
    {
        await using var cmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, procName);
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = questionId });
        cmd.Parameters.Add(new SqlParameter("@StudentAnswer", SqlDbType.NVarChar, -1)
        {
            Value = studentAnswer is null ? DBNull.Value : studentAnswer
        });
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task<StudentExamSubmissionSummary> ExecuteCorrectionAsync(
        SqlConnection connection, int studentId, int examId, CancellationToken cancellationToken)
    {
        await using var cmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Exam_Correction");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("sp_Exam_Correction did not return a result row.");
        }

        return new StudentExamSubmissionSummary
        {
            StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
            ExamID = reader.GetInt32(reader.GetOrdinal("ExamID")),
            CorrectAnswers = reader.GetInt32(reader.GetOrdinal("CorrectAnswers")),
            TotalQuestions = reader.GetInt32(reader.GetOrdinal("TotalQuestions")),
            FinalScore = reader.GetDecimal(reader.GetOrdinal("FinalScore"))
        };
    }

    private static bool IsKnownAnswerSqlError(int number) =>
        number is (>= 50701 and <= 50706) or (>= 50710 and <= 50713) or 50720 or 50721 or 50730 or 50731;

    private static StudentQueryResult<T> MapAnswerSqlError<T>(SqlException ex) => ex.Number switch
    {
        50701 or 50703 or 50710 or 50720 =>
            StudentQueryResult<T>.Failure(StudentQueryStatus.NotFound, ex.Message),
        50702 or 50711 or 50721 or 50730 or 50731 =>
            StudentQueryResult<T>.Failure(StudentQueryStatus.Conflict, ex.Message),
        _ =>
            StudentQueryResult<T>.Failure(StudentQueryStatus.InvalidInput, ex.Message)
    };

    private static bool IsKnownSubmitSqlError(int number) =>
        number is >= 50801 and <= 50810;

    private static StudentQueryResult<T> MapSubmitSqlError<T>(SqlException ex) => ex.Number switch
    {
        50802 => StudentQueryResult<T>.Failure(StudentQueryStatus.NotFound, ex.Message),
        50803 or 50804 or 50807 or 50810 =>
            StudentQueryResult<T>.Failure(StudentQueryStatus.Conflict, ex.Message),
        _ => StudentQueryResult<T>.Failure(StudentQueryStatus.InvalidInput, ex.Message)
    };

    private static bool IsKnownCorrectionSqlError(int number) =>
        number is >= 50901 and <= 50903;

    private static StudentQueryResult<T> MapCorrectionSqlError<T>(SqlException ex) => ex.Number switch
    {
        50901 => StudentQueryResult<T>.Failure(StudentQueryStatus.NotFound, ex.Message),
        _ => StudentQueryResult<T>.Failure(StudentQueryStatus.Conflict, ex.Message)
    };
}
