using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Instructor;

/// <summary>
/// ADO.NET repository for instructor exam management using existing SQL Server stored procedures.
/// </summary>
public sealed class InstructorExamsRepository : IInstructorExamsRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public InstructorExamsRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<InstructorExamQueryResult<CourseExamsDataset>> GetCourseExamsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return InstructorExamQueryResult<CourseExamsDataset>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        if (await GetCourseNameAsync(connection, courseId, cancellationToken) is null)
        {
            return InstructorExamQueryResult<CourseExamsDataset>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified course does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, courseId, cancellationToken))
        {
            return InstructorExamQueryResult<CourseExamsDataset>.Failure(
                InstructorExamQueryStatus.Forbidden, "This course is not assigned to the specified instructor.");
        }

        var (mcqCount, tfCount) = await GetCourseQuestionCountsAsync(connection, courseId, cancellationToken);
        var exams = await GetExamsByCourseAsync(connection, courseId, cancellationToken);

        Dictionary<int, int> attemptCounts = [];
        if (exams.Count > 0)
        {
            var examIds = exams.Select(e => e.ExamID).ToHashSet();
            attemptCounts = await GetAttemptCountsByExamIdsAsync(connection, examIds, cancellationToken);
        }

        var summaries = exams.Select(e => new InstructorCourseExamSummary
        {
            ExamID = e.ExamID,
            Title = e.Title,
            ExamDate = e.ExamDate,
            Duration = e.Duration,
            AttemptsCount = attemptCounts.GetValueOrDefault(e.ExamID, 0)
        }).ToList();

        return InstructorExamQueryResult<CourseExamsDataset>.Success(new CourseExamsDataset
        {
            CourseID = courseId,
            AvailableMcqCount = mcqCount,
            AvailableTfCount = tfCount,
            Exams = summaries
        });
    }

    /// <inheritdoc />
    public async Task<InstructorExamQueryResult<GeneratedExamDataset>> GenerateExamAsync(
        int instructorId, int courseId, string? title, int duration, int mcqCount, int tfCount,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return InstructorExamQueryResult<GeneratedExamDataset>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        var courseName = await GetCourseNameAsync(connection, courseId, cancellationToken);
        if (courseName is null)
        {
            return InstructorExamQueryResult<GeneratedExamDataset>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified course does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, courseId, cancellationToken))
        {
            return InstructorExamQueryResult<GeneratedExamDataset>.Failure(
                InstructorExamQueryStatus.Forbidden, "This course is not assigned to the specified instructor.");
        }

        var effectiveTitle = string.IsNullOrWhiteSpace(title) ? $"{courseName} Exam" : title.Trim();

        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Generate");
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 150) { Value = effectiveTitle });
        cmd.Parameters.Add(new SqlParameter("@MCQCount", SqlDbType.Int) { Value = mcqCount });
        cmd.Parameters.Add(new SqlParameter("@TFCount", SqlDbType.Int) { Value = tfCount });
        cmd.Parameters.Add(new SqlParameter("@Duration", SqlDbType.Int) { Value = duration });
        cmd.Parameters.Add(new SqlParameter("@ExamDate", SqlDbType.DateTime) { Value = DBNull.Value });
        var newExamIdParam = new SqlParameter("@NewExamID", SqlDbType.Int) { Direction = ParameterDirection.Output };
        cmd.Parameters.Add(newExamIdParam);

        try
        {
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                throw new InvalidOperationException("sp_Exam_Generate did not return the generated exam header.");
            }

            var generated = new GeneratedExamDataset
            {
                ExamID = reader.GetInt32(reader.GetOrdinal("ExamID")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                ExamDate = reader.GetDateTime(reader.GetOrdinal("ExamDate")),
                Duration = reader.GetInt32(reader.GetOrdinal("Duration")),
                CourseID = courseId,
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                QuestionsCount = reader.GetInt32(reader.GetOrdinal("QuestionsCount"))
            };

            return InstructorExamQueryResult<GeneratedExamDataset>.Success(generated);
        }
        catch (SqlException ex) when (ex.Number is >= 50501 and <= 50509)
        {
            return ex.Number switch
            {
                50501 => InstructorExamQueryResult<GeneratedExamDataset>.Failure(
                    InstructorExamQueryStatus.NotFound, "The specified course does not exist."),
                50506 => InstructorExamQueryResult<GeneratedExamDataset>.Failure(
                    InstructorExamQueryStatus.Conflict, "Not enough MCQ questions available in this course."),
                50507 => InstructorExamQueryResult<GeneratedExamDataset>.Failure(
                    InstructorExamQueryStatus.Conflict, "Not enough True/False questions available in this course."),
                _ => InstructorExamQueryResult<GeneratedExamDataset>.Failure(
                    InstructorExamQueryStatus.InvalidInput, "Invalid exam generation parameters.")
            };
        }
    }

    /// <inheritdoc />
    public async Task<InstructorExamQueryResult<ExamQuestionsDataset>> GetExamQuestionsAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return InstructorExamQueryResult<ExamQuestionsDataset>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        var examHeader = await GetExamHeaderAsync(connection, examId, cancellationToken);
        if (examHeader is null)
        {
            return InstructorExamQueryResult<ExamQuestionsDataset>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified exam does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, examHeader.CourseID, cancellationToken))
        {
            return InstructorExamQueryResult<ExamQuestionsDataset>.Failure(
                InstructorExamQueryStatus.Forbidden, "This exam's course is not assigned to the specified instructor.");
        }

        var reportQuestions = await GetReportExamQuestionsAsync(connection, examId, cancellationToken);
        var modelAnswers = await GetExamModelAnswersAsync(connection, examId, cancellationToken);
        var gradedStudentIds = await GetGradedStudentIdsForExamAsync(connection, examId, cancellationToken);

        Dictionary<int, int> correctCountsByQuestion = [];
        if (gradedStudentIds.Count > 0)
        {
            correctCountsByQuestion = await GetCorrectCountsByQuestionAsync(
                connection, examId, gradedStudentIds, cancellationToken);
        }

        var questions = new List<InstructorExamQuestionDetail>(reportQuestions.Count);
        foreach (var q in reportQuestions)
        {
            if (!modelAnswers.TryGetValue(q.QuestionID, out var modelAnswer))
            {
                throw new InvalidOperationException(
                    $"ModelAnswer for QuestionID {q.QuestionID} in ExamID {examId} was not found.");
            }

            questions.Add(new InstructorExamQuestionDetail
            {
                QuestionNumber = q.QuestionNumber,
                QuestionID = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = q.QuestionType,
                ModelAnswer = modelAnswer,
                CorrectAnswersCount = correctCountsByQuestion.GetValueOrDefault(q.QuestionID, 0),
                Choices = q.Choices
            });
        }

        return InstructorExamQueryResult<ExamQuestionsDataset>.Success(new ExamQuestionsDataset
        {
            Exam = examHeader,
            GradedAttemptsCount = gradedStudentIds.Count,
            Questions = questions
        });
    }

    /// <inheritdoc />
    public async Task<InstructorExamQueryResult<InstructorExamHeader>> UpdateExamAsync(
        int instructorId, int examId, string title, int duration, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return InstructorExamQueryResult<InstructorExamHeader>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        var existingExam = await GetExamHeaderAsync(connection, examId, cancellationToken);
        if (existingExam is null)
        {
            return InstructorExamQueryResult<InstructorExamHeader>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified exam does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, existingExam.CourseID, cancellationToken))
        {
            return InstructorExamQueryResult<InstructorExamHeader>.Failure(
                InstructorExamQueryStatus.Forbidden, "This exam's course is not assigned to the specified instructor.");
        }

        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Update");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 150) { Value = title });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = existingExam.CourseID });
        cmd.Parameters.Add(new SqlParameter("@Duration", SqlDbType.Int) { Value = duration });
        cmd.Parameters.Add(new SqlParameter("@ExamDate", SqlDbType.DateTime) { Value = DBNull.Value });

        try
        {
            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (SqlException ex) when (ex.Number is 50301 or 50302 or 50303 or 50310 or 50311 or 50313)
        {
            return ex.Number switch
            {
                50313 => InstructorExamQueryResult<InstructorExamHeader>.Failure(
                    InstructorExamQueryStatus.Conflict, "Cannot update an exam that already has student attempts."),
                50310 or 50303 => InstructorExamQueryResult<InstructorExamHeader>.Failure(
                    InstructorExamQueryStatus.NotFound, "The specified exam or course does not exist."),
                _ => InstructorExamQueryResult<InstructorExamHeader>.Failure(
                    InstructorExamQueryStatus.InvalidInput, "Invalid exam update parameters.")
            };
        }

        var updated = await GetExamHeaderAsync(connection, examId, cancellationToken)
            ?? throw new InvalidOperationException($"Updated ExamID {examId} could not be retrieved.");

        return InstructorExamQueryResult<InstructorExamHeader>.Success(updated);
    }

    /// <inheritdoc />
    public async Task<InstructorExamQueryResult<bool>> DeleteExamAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return InstructorExamQueryResult<bool>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        var existingExam = await GetExamHeaderAsync(connection, examId, cancellationToken);
        if (existingExam is null)
        {
            return InstructorExamQueryResult<bool>.Failure(
                InstructorExamQueryStatus.NotFound, "The specified exam does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, existingExam.CourseID, cancellationToken))
        {
            return InstructorExamQueryResult<bool>.Failure(
                InstructorExamQueryStatus.Forbidden, "This exam's course is not assigned to the specified instructor.");
        }

        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Delete");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });

        try
        {
            await cmd.ExecuteNonQueryAsync(cancellationToken);
            return InstructorExamQueryResult<bool>.Success(true);
        }
        catch (SqlException ex) when (ex.Number is 50320 or 50321)
        {
            return ex.Number switch
            {
                50321 => InstructorExamQueryResult<bool>.Failure(
                    InstructorExamQueryStatus.Conflict, "Cannot delete an exam that already has student attempts."),
                _ => InstructorExamQueryResult<bool>.Failure(
                    InstructorExamQueryStatus.NotFound, "The specified exam does not exist.")
            };
        }
    }

    private static async Task<bool> InstructorExistsAsync(
        SqlConnection connection, int instructorId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_select_instructor");
        cmd.Parameters.Add(new SqlParameter("@instructorid", SqlDbType.Int) { Value = instructorId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<string?> GetCourseNameAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Course_Select");
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        cmd.Parameters.Add(new SqlParameter("@CourseName", SqlDbType.NVarChar, 100) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? reader.GetString(reader.GetOrdinal("CourseName"))
            : null;
    }

    private static async Task<bool> IsCourseAssignedAsync(
        SqlConnection connection, int instructorId, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Teaches_Select");
        cmd.Parameters.Add(new SqlParameter("@InstructorID", SqlDbType.Int) { Value = instructorId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<(int McqCount, int TfCount)> GetCourseQuestionCountsAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var typeOrd = reader.GetOrdinal("QuestionType");
        int mcq = 0, tf = 0;
        while (await reader.ReadAsync(cancellationToken))
        {
            var qType = reader.GetString(typeOrd);
            if (string.Equals(qType, "MCQ", StringComparison.OrdinalIgnoreCase)) mcq++;
            else if (string.Equals(qType, "TF", StringComparison.OrdinalIgnoreCase)) tf++;
        }

        return (mcq, tf);
    }

    private static async Task<List<InstructorExamHeader>> GetExamsByCourseAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        var exams = new List<InstructorExamHeader>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Select");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var idOrd = reader.GetOrdinal("ExamID");
        var titleOrd = reader.GetOrdinal("Title");
        var dateOrd = reader.GetOrdinal("ExamDate");
        var durOrd = reader.GetOrdinal("Duration");
        var courseIdOrd = reader.GetOrdinal("CourseID");
        var courseNameOrd = reader.GetOrdinal("CourseName");

        while (await reader.ReadAsync(cancellationToken))
        {
            exams.Add(new InstructorExamHeader
            {
                ExamID = reader.GetInt32(idOrd),
                Title = reader.GetString(titleOrd),
                ExamDate = reader.GetDateTime(dateOrd),
                Duration = reader.GetInt32(durOrd),
                CourseID = reader.GetInt32(courseIdOrd),
                CourseName = reader.GetString(courseNameOrd)
            });
        }

        return exams;
    }

    private static async Task<InstructorExamHeader?> GetExamHeaderAsync(
        SqlConnection connection, int examId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Select");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new InstructorExamHeader
        {
            ExamID = reader.GetInt32(reader.GetOrdinal("ExamID")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            ExamDate = reader.GetDateTime(reader.GetOrdinal("ExamDate")),
            Duration = reader.GetInt32(reader.GetOrdinal("Duration")),
            CourseID = reader.GetInt32(reader.GetOrdinal("CourseID")),
            CourseName = reader.GetString(reader.GetOrdinal("CourseName"))
        };
    }

    private static async Task<Dictionary<int, int>> GetAttemptCountsByExamIdsAsync(
        SqlConnection connection, HashSet<int> examIds, CancellationToken cancellationToken)
    {
        var counts = new Dictionary<int, int>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var examIdOrd = reader.GetOrdinal("ExamID");
        while (await reader.ReadAsync(cancellationToken))
        {
            var eId = reader.GetInt32(examIdOrd);
            if (examIds.Contains(eId))
            {
                counts[eId] = counts.GetValueOrDefault(eId, 0) + 1;
            }
        }

        return counts;
    }

    private static async Task<HashSet<int>> GetGradedStudentIdsForExamAsync(
        SqlConnection connection, int examId, CancellationToken cancellationToken)
    {
        var studentIds = new HashSet<int>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var studentIdOrd = reader.GetOrdinal("StudentID");
        var submitOrd = reader.GetOrdinal("SubmitTime");
        var scoreOrd = reader.GetOrdinal("Score");

        while (await reader.ReadAsync(cancellationToken))
        {
            if (!reader.IsDBNull(submitOrd) && !reader.IsDBNull(scoreOrd))
            {
                studentIds.Add(reader.GetInt32(studentIdOrd));
            }
        }

        return studentIds;
    }

    private static async Task<Dictionary<int, int>> GetCorrectCountsByQuestionAsync(
        SqlConnection connection, int examId, HashSet<int> gradedStudentIds, CancellationToken cancellationToken)
    {
        var counts = new Dictionary<int, int>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var studentIdOrd = reader.GetOrdinal("StudentID");
        var qIdOrd = reader.GetOrdinal("QuestionID");
        var gradeOrd = reader.GetOrdinal("Grade");

        while (await reader.ReadAsync(cancellationToken))
        {
            var sId = reader.GetInt32(studentIdOrd);
            if (!gradedStudentIds.Contains(sId)) continue;

            if (!reader.IsDBNull(gradeOrd) && reader.GetByte(gradeOrd) == 1)
            {
                var qId = reader.GetInt32(qIdOrd);
                counts[qId] = counts.GetValueOrDefault(qId, 0) + 1;
            }
        }

        return counts;
    }

    private static async Task<List<(int QuestionNumber, int QuestionID, string QuestionText, string QuestionType, List<InstructorExamChoiceReview> Choices)>>
        GetReportExamQuestionsAsync(SqlConnection connection, int examId, CancellationToken cancellationToken)
    {
        var list = new List<(int, int, string, string, List<InstructorExamChoiceReview>)>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Report_ExamQuestions");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var qNumOrd = reader.GetOrdinal("QuestionNumber");
        var qIdOrd = reader.GetOrdinal("QuestionID");
        var qTextOrd = reader.GetOrdinal("QuestionText");
        var qTypeOrd = reader.GetOrdinal("QuestionType");
        var choiceAOrd = reader.GetOrdinal("ChoiceA");
        var choiceBOrd = reader.GetOrdinal("ChoiceB");
        var choiceCOrd = reader.GetOrdinal("ChoiceC");
        var choiceDOrd = reader.GetOrdinal("ChoiceD");

        while (await reader.ReadAsync(cancellationToken))
        {
            var qNumber = Convert.ToInt32(reader.GetValue(qNumOrd));
            var qId = reader.GetInt32(qIdOrd);
            var qText = reader.GetString(qTextOrd);
            var qType = reader.GetString(qTypeOrd);

            var choices = new List<InstructorExamChoiceReview>();
            if (string.Equals(qType, "MCQ", StringComparison.OrdinalIgnoreCase))
            {
                AddChoiceIfPresent(choices, "1", reader, choiceAOrd);
                AddChoiceIfPresent(choices, "2", reader, choiceBOrd);
                AddChoiceIfPresent(choices, "3", reader, choiceCOrd);
                AddChoiceIfPresent(choices, "4", reader, choiceDOrd);
            }

            list.Add((qNumber, qId, qText, qType, choices));
        }

        return list;
    }

    private static async Task<Dictionary<int, string>> GetExamModelAnswersAsync(
        SqlConnection connection, int examId, CancellationToken cancellationToken)
    {
        var map = new Dictionary<int, string>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var qIdOrd = reader.GetOrdinal("QuestionID");
        var modelOrd = reader.GetOrdinal("ModelAnswer");
        while (await reader.ReadAsync(cancellationToken))
        {
            map[reader.GetInt32(qIdOrd)] = reader.GetString(modelOrd);
        }

        return map;
    }

    private static void AddChoiceIfPresent(
        List<InstructorExamChoiceReview> choices, string value, SqlDataReader reader, int ordinal)
    {
        if (!reader.IsDBNull(ordinal))
        {
            choices.Add(new InstructorExamChoiceReview
            {
                Value = value,
                Text = reader.GetString(ordinal)
            });
        }
    }

    private static SqlCommand CreateStoredProcCommand(SqlConnection connection, string procedureName) =>
        new(procedureName, connection) { CommandType = CommandType.StoredProcedure };
}
