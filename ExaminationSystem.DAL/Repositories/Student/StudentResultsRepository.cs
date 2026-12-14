using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Student;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Student;

/// <summary>
/// ADO.NET repository for retrieving student exam results and completed answer reviews.
/// </summary>
public sealed class StudentResultsRepository : IStudentResultsRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StudentResultsRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<IReadOnlyList<StudentExamAttemptHeader>>> GetStudentResultsAsync(
        int studentId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        var student = await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId, cancellationToken);
        if (student is null)
        {
            return StudentQueryResult<IReadOnlyList<StudentExamAttemptHeader>>.Failure(
                StudentQueryStatus.NotFound, "The specified student does not exist.");
        }

        var attempts = await StudentRepositoryHelpers.GetStudentExamRowsAsync(connection, studentId, null, cancellationToken);
        if (attempts.Count == 0)
        {
            return StudentQueryResult<IReadOnlyList<StudentExamAttemptHeader>>.Success([]);
        }

        var examsById = (await StudentRepositoryHelpers.GetExamsAsync(connection, null, null, cancellationToken))
            .ToDictionary(e => e.ExamID);

        var headers = new List<StudentExamAttemptHeader>(attempts.Count);
        foreach (var attempt in attempts)
        {
            examsById.TryGetValue(attempt.ExamID, out var exam);
            headers.Add(new StudentExamAttemptHeader
            {
                StudentID = attempt.StudentID,
                StudentName = attempt.StudentName,
                ExamID = attempt.ExamID,
                ExamTitle = attempt.Title,
                CourseID = exam?.CourseID ?? 0,
                CourseName = exam?.CourseName ?? string.Empty,
                ExamDate = exam?.ExamDate ?? DateTime.MinValue,
                Duration = exam?.Duration ?? 0,
                Score = attempt.Score,
                StartTime = attempt.StartTime,
                SubmitTime = attempt.SubmitTime
            });
        }

        return StudentQueryResult<IReadOnlyList<StudentExamAttemptHeader>>.Success(
            headers.OrderByDescending(h => h.StartTime).ThenByDescending(h => h.ExamID).ToList());
    }

    /// <inheritdoc />
    public async Task<StudentQueryResult<StudentExamResultDataset>> GetStudentExamResultDetailAsync(
        int studentId, int examId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        var student = await StudentRepositoryHelpers.GetStudentByIdAsync(connection, studentId, cancellationToken);
        if (student is null)
        {
            return StudentQueryResult<StudentExamResultDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified student does not exist.");
        }

        var exam = (await StudentRepositoryHelpers.GetExamsAsync(connection, examId, null, cancellationToken)).FirstOrDefault();
        if (exam is null)
        {
            return StudentQueryResult<StudentExamResultDataset>.Failure(
                StudentQueryStatus.NotFound, "The specified exam does not exist.");
        }

        var attempt = (await StudentRepositoryHelpers.GetStudentExamRowsAsync(
            connection, studentId, examId, cancellationToken)).FirstOrDefault();
        if (attempt is null)
        {
            return StudentQueryResult<StudentExamResultDataset>.Failure(
                StudentQueryStatus.NotFound, "No exam attempt was found for the specified student and exam.");
        }

        // Never expose model answers until the exam is both submitted and graded.
        if (!attempt.SubmitTime.HasValue || !attempt.Score.HasValue)
        {
            return StudentQueryResult<StudentExamResultDataset>.Failure(
                StudentQueryStatus.Conflict, "Exam result and answer review are only available after submission and grading.");
        }

        var reportQuestions = await StudentRepositoryHelpers.GetReportExamQuestionsAsync(connection, examId, cancellationToken);
        var modelAnswers = await GetExamModelAnswersAsync(connection, examId, cancellationToken);
        var studentAnswers = await StudentRepositoryHelpers.GetStudentExamQuestionRowsAsync(connection, studentId, examId, cancellationToken);

        var questions = new List<StudentExamQuestionItem>(reportQuestions.Count);
        foreach (var q in reportQuestions)
        {
            if (!modelAnswers.TryGetValue(q.QuestionID, out var modelAnswer))
            {
                throw new InvalidOperationException(
                    $"ModelAnswer for QuestionID {q.QuestionID} in ExamID {examId} was not found.");
            }

            studentAnswers.TryGetValue(q.QuestionID, out var ans);
            questions.Add(new StudentExamQuestionItem
            {
                QuestionNumber = q.QuestionNumber,
                QuestionID = q.QuestionID,
                QuestionText = q.QuestionText,
                QuestionType = q.QuestionType,
                StudentAnswer = ans.StudentAnswer,
                ModelAnswer = modelAnswer,
                Grade = ans.Grade,
                Choices = q.Choices
            });
        }

        return StudentQueryResult<StudentExamResultDataset>.Success(new StudentExamResultDataset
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
                Score = attempt.Score,
                StartTime = attempt.StartTime,
                SubmitTime = attempt.SubmitTime
            },
            Questions = questions
        });
    }

    private static async Task<Dictionary<int, string>> GetExamModelAnswersAsync(
        SqlConnection connection, int examId, CancellationToken cancellationToken)
    {
        var map = new Dictionary<int, string>();
        await using var cmd = StudentRepositoryHelpers.CreateStoredProcCommand(connection, "dbo.sp_Exam_Question_Select");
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
}
