using ExaminationSystem.BLL.DTOs.Student.Responses;

namespace ExaminationSystem.BLL.Interfaces.Student;

/// <summary>
/// Business service contract for student enrolled courses, topics, and available exams.
/// </summary>
public interface IStudentCoursesService
{
    Task<StudentServiceResult<IReadOnlyList<StudentCourseResponseDto>>> GetCoursesAsync(
        int studentId,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<StudentCourseTopicsResponseDto>> GetCourseTopicsAsync(
        int studentId,
        int courseId,
        CancellationToken cancellationToken = default);

    Task<StudentServiceResult<StudentCourseExamsResponseDto>> GetCourseExamsAsync(
        int studentId,
        int courseId,
        CancellationToken cancellationToken = default);
}
