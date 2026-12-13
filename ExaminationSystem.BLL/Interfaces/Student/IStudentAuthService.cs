using ExaminationSystem.BLL.DTOs.Student.Requests;
using ExaminationSystem.BLL.DTOs.Student.Responses;

namespace ExaminationSystem.BLL.Interfaces.Student;

/// <summary>
/// Business service contract for student identification and profile retrieval.
/// </summary>
public interface IStudentAuthService
{
    Task<StudentServiceResult<StudentProfileResponseDto>> LoginAsync(
        StudentLoginRequestDto request,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<StudentFullProfileResponseDto>> GetProfileAsync(
        int studentId,
        CancellationToken cancellationToken = default);
}
