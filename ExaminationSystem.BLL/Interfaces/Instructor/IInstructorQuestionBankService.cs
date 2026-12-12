using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;

namespace ExaminationSystem.BLL.Interfaces.Instructor;

/// <summary>
/// Business service contract for instructor question bank management (list, add, update, delete).
/// </summary>
public interface IInstructorQuestionBankService
{
    Task<InstructorQuestionBankResult<InstructorCourseQuestionsResponseDto>> GetCourseQuestionsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default);

    Task<InstructorQuestionBankResult<InstructorQuestionBankItemDto>> CreateQuestionAsync(
        int instructorId, int courseId, UpsertQuestionRequestDto request,
        CancellationToken cancellationToken = default);

    Task<InstructorQuestionBankResult<InstructorQuestionBankItemDto>> UpdateQuestionAsync(
        int instructorId, int questionId, UpsertQuestionRequestDto request,
        CancellationToken cancellationToken = default);

    Task<InstructorQuestionBankResult<bool>> DeleteQuestionAsync(
        int instructorId, int questionId, CancellationToken cancellationToken = default);
}
