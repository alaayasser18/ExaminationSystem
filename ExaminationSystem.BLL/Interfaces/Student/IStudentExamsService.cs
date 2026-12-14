using ExaminationSystem.BLL.DTOs.Student.Requests;
using ExaminationSystem.BLL.DTOs.Student.Responses;

namespace ExaminationSystem.BLL.Interfaces.Student;

/// <summary>
/// Business service contract for taking, saving, submitting, and grading student exams.
/// </summary>
public interface IStudentExamsService
{
    Task<StudentServiceResult<StudentExamSessionResponseDto>> StartOrResumeExamAsync(
        int studentId,
        int examId,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<StudentExamSessionResponseDto>> EnterExamAsync(
        StudentEnterExamRequestDto request,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<SavedStudentAnswerResponseDto>> SaveAnswerAsync(
        int studentId,
        int examId,
        int questionId,
        SaveStudentAnswerRequestDto? request,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<bool>> DeleteAnswerAsync(
        int studentId,
        int examId,
        int questionId,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<StudentExamSubmissionResponseDto>> SubmitExamAsync(
        int studentId,
        int examId,
        SubmitExamRequestDto? request,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<StudentExamSubmissionResponseDto>> CorrectExamAsync(
        int studentId,
        int examId,
        CancellationToken cancellationToken = default);
}
