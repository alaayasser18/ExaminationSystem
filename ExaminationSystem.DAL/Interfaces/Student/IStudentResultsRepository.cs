using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Student;

public sealed class StudentExamResultDataset
{
    public StudentExamAttemptHeader Attempt { get; init; } = new();
    public IReadOnlyList<StudentExamQuestionItem> Questions { get; init; } = [];
}

/// <summary>
/// Data access contract for retrieving student exam results and completed answer reviews.
/// </summary>
public interface IStudentResultsRepository
{
    Task<StudentQueryResult<IReadOnlyList<StudentExamAttemptHeader>>> GetStudentResultsAsync(
        int studentId, CancellationToken cancellationToken = default);

    Task<StudentQueryResult<StudentExamResultDataset>> GetStudentExamResultDetailAsync(
        int studentId, int examId, CancellationToken cancellationToken = default);
}
