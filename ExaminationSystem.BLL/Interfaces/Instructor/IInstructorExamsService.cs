using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for instructor exam management (list, generate, view questions, update, delete).
/// </summary>
public interface IInstructorExamsService
{
    Task<InstructorExamResult<InstructorCourseExamsResponseDto>> GetCourseExamsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default);

    Task<InstructorExamResult<GeneratedExamResponseDto>> GenerateExamAsync(
        int instructorId, int courseId, GenerateExamRequestDto request,
        CancellationToken cancellationToken = default);

    Task<InstructorExamResult<InstructorExamQuestionsResponseDto>> GetExamQuestionsAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default);

    Task<InstructorExamResult<UpdatedExamResponseDto>> UpdateExamAsync(
        int instructorId, int examId, UpdateExamRequestDto request,
        CancellationToken cancellationToken = default);

    Task<InstructorExamResult<bool>> DeleteExamAsync(
        int instructorId, int examId, CancellationToken cancellationToken = default);
}
