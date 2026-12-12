using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for retrieving a student's completed exam answer review.
/// </summary>
public interface IInstructorStudentAnswersService
{
    /// <summary>
    /// Retrieves the full question-by-question answer review for a student's completed exam attempt.
    /// </summary>
    Task<InstructorStudentAnswersResult> GetStudentExamAnswersAsync(
        int instructorId,
        int examId,
        int studentId,
        CancellationToken cancellationToken = default);
}
