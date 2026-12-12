using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Instructor;

/// <summary>
/// ADO.NET repository for validating and retrieving a student's completed exam answer review
/// using bounded, exam-scoped stored procedure calls.
/// </summary>
public sealed class InstructorStudentAnswersRepository : IInstructorStudentAnswersRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public InstructorStudentAnswersRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<StudentAnswersQueryResult> GetStudentExamAnswersAsync(
        int instructorId,
        int examId,
        int studentId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        // 1. Verify instructor exists.
        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return StudentAnswersQueryResult.NotFound("The specified instructor does not exist.");
        }

        // 2. Verify exam exists and retrieve its title and course ID.
        var exam = await GetExamHeaderAsync(connection, examId, cancellationToken);
        if (exam is null)
        {
            return StudentAnswersQueryResult.NotFound("The specified exam does not exist.");
        }

        // 3. Verify teaching assignment before accessing student attempt or model answers.
        if (!await IsCourseAssignedToInstructorAsync(connection, instructorId, exam.Value.CourseId, cancellationToken))
        {
            return StudentAnswersQueryResult.Forbidden("This exam's course is not assigned to the specified instructor.");
        }

        // 4. Verify student exists and is enrolled in the exam's course.
        var studentName = await GetStudentNameAsync(connection, studentId, cancellationToken);
        if (studentName is null)
        {
            return StudentAnswersQueryResult.NotFound("The specified student does not exist.");
        }

        if (!await IsStudentEnrolledAsync(connection, studentId, exam.Value.CourseId, cancellationToken))
        {
            return StudentAnswersQueryResult.NotFound("The specified student is not enrolled in this exam's course.");
        }

        // 5. Verify Student_Exam attempt exists and is both submitted and graded.
        var attempt = await GetStudentExamAttemptAsync(
            connection, studentId, examId, studentName, exam.Value.Title, exam.Value.CourseId, cancellationToken);

        if (attempt is null)
        {
            return StudentAnswersQueryResult.NotFound("No exam attempt was found for the specified student and exam.");
        }

        if (!attempt.SubmitTime.HasValue || !attempt.Score.HasValue)
        {
            return StudentAnswersQueryResult.Conflict(
                "Answer review is only available after the exam attempt has been submitted and graded.");
        }

        // 6. Retrieve exam questions + choices, model answers, and student answers in 3 bounded calls.
        var reportQuestions = await GetExamQuestionsWithChoicesAsync(connection, examId, cancellationToken);
        var modelAnswers = await GetExamModelAnswersAsync(connection, examId, cancellationToken);
        var studentAnswers = await GetStudentExamQuestionRowsAsync(connection, studentId, examId, cancellationToken);

        var questions = new List<InstructorExamQuestionReview>(reportQuestions.Count);
        foreach (var q in reportQuestions)
        {
            if (!modelAnswers.TryGetValue(q.QuestionID, out var modelAnswer))
            {
                throw new InvalidOperationException(
                    $"ModelAnswer for QuestionID {q.QuestionID} in ExamID {examId} was not found.");
            }

            studentAnswers.TryGetValue(q.QuestionID, out var answerRow);

            questions.Add(new InstructorExamQuestionReview
            {
                QuestionNumber = q.QuestionNumber,
                QuestionID = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = q.QuestionType,
                ModelAnswer = modelAnswer,
                StudentAnswer = answerRow.StudentAnswer,
                Grade = answerRow.Grade,
                Choices = q.Choices
            });
        }

        return StudentAnswersQueryResult.Success(new StudentExamAnswersDataset
        {
            Attempt = attempt,
            Questions = questions
        });
    }

    private static async Task<bool> InstructorExistsAsync(
        SqlConnection connection, int instructorId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_select_instructor");
        cmd.Parameters.Add(new SqlParameter("@instructorid", SqlDbType.Int) { Value = instructorId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<(string Title, int CourseId)?> GetExamHeaderAsync(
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

        return (
            reader.GetString(reader.GetOrdinal("Title")),
            reader.GetInt32(reader.GetOrdinal("CourseID"))
        );
    }

    private static async Task<bool> IsCourseAssignedToInstructorAsync(
        SqlConnection connection, int instructorId, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Teaches_Select");
        cmd.Parameters.Add(new SqlParameter("@InstructorID", SqlDbType.Int) { Value = instructorId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<string?> GetStudentNameAsync(
        SqlConnection connection, int studentId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_select_student");
        cmd.Parameters.Add(new SqlParameter("@studentid", SqlDbType.Int) { Value = studentId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return reader.GetString(reader.GetOrdinal("StudentName"));
    }

    private static async Task<bool> IsStudentEnrolledAsync(
        SqlConnection connection, int studentId, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Course_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<InstructorStudentExamReview?> GetStudentExamAttemptAsync(
        SqlConnection connection,
        int studentId,
        int examId,
        string studentName,
        string examTitle,
        int courseId,
        CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var scoreOrd = reader.GetOrdinal("Score");
        var startOrd = reader.GetOrdinal("StartTime");
        var submitOrd = reader.GetOrdinal("SubmitTime");

        return new InstructorStudentExamReview
        {
            StudentID = studentId,
            StudentName = studentName,
            ExamID = examId,
            ExamTitle = examTitle,
            CourseID = courseId,
            Score = reader.IsDBNull(scoreOrd) ? null : reader.GetDecimal(scoreOrd),
            StartTime = reader.GetDateTime(startOrd),
            SubmitTime = reader.IsDBNull(submitOrd) ? null : reader.GetDateTime(submitOrd)
        };
    }

    private static async Task<List<(int QuestionNumber, int QuestionID, string QuestionText, string QuestionType, List<InstructorExamChoiceReview> Choices)>>
        GetExamQuestionsWithChoicesAsync(SqlConnection connection, int examId, CancellationToken cancellationToken)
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
        var modelAnsOrd = reader.GetOrdinal("ModelAnswer");

        while (await reader.ReadAsync(cancellationToken))
        {
            map[reader.GetInt32(qIdOrd)] = reader.GetString(modelAnsOrd);
        }

        return map;
    }

    private static async Task<Dictionary<int, (string? StudentAnswer, byte? Grade)>> GetStudentExamQuestionRowsAsync(
        SqlConnection connection, int studentId, int examId, CancellationToken cancellationToken)
    {
        var map = new Dictionary<int, (string?, byte?)>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var qIdOrd = reader.GetOrdinal("QuestionID");
        var ansOrd = reader.GetOrdinal("StudentAnswer");
        var gradeOrd = reader.GetOrdinal("Grade");

        while (await reader.ReadAsync(cancellationToken))
        {
            var qId = reader.GetInt32(qIdOrd);
            var ans = reader.IsDBNull(ansOrd) ? null : reader.GetString(ansOrd);
            byte? grade = reader.IsDBNull(gradeOrd) ? null : reader.GetByte(gradeOrd);
            map[qId] = (ans, grade);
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
