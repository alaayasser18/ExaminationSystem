using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Student;

public sealed class StudentExamSessionDataset
{
    public StudentExamAttemptHeader Attempt { get; init; } = new();
    public bool IsResumed { get; init; }
    public IReadOnlyList<StudentExamQuestionItem> Questions { get; init; } = [];
}

/// <summary>
/// Data access contract for starting/resuming exams, saving answers, submitting, and correcting exams.
/// </summary>
public interface IStudentExamsRepository
{
    Task<StudentQueryResult<StudentExamSessionDataset>> StartOrResumeExamAsync(
        int studentId, int examId, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<StudentExamSessionDataset>> EnterExamByCourseAsync(
        int? studentId, string studentName, int courseId, int? examId, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<string?>> SaveAnswerAsync(
        int studentId, int examId, int questionId, string? studentAnswer, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<bool>> DeleteAnswerAsync(
        int studentId, int examId, int questionId, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<StudentExamSubmissionSummary>> SubmitExamAsync(
        int studentId, int examId, string answersJson, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<StudentExamSubmissionSummary>> CorrectExamAsync(
        int studentId, int examId, CancellationToken cancellationToken = default);
}
