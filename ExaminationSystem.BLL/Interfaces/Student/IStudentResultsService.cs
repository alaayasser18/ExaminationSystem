using ExaminationSystem.BLL.DTOs.Student.Responses;

namespace ExaminationSystem.BLL.Interfaces.Student;

/// <summary>
/// Business service contract for student exam history and graded answer reviews.
/// </summary>
public interface IStudentResultsService
{
    Task<StudentServiceResult<StudentResultsSummaryResponseDto>> GetResultsAsync(
        int studentId,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<StudentExamResultDetailResponseDto>> GetExamResultDetailAsync(
        int studentId,
        int examId,
        CancellationToken cancellationToken = default);
}
