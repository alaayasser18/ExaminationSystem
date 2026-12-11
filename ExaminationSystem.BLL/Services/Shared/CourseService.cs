using ExaminationSystem.BLL.DTOs.Shared.Responses;
using ExaminationSystem.BLL.Interfaces.Shared;
using ExaminationSystem.DAL.Interfaces.Shared;

namespace ExaminationSystem.BLL.Services.Shared;

/// <summary>
/// Business service for shared course operations.
/// </summary>
public sealed class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CourseResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _courseRepository.GetAllAsync(cancellationToken);

        return courses.Select(course => new CourseResponseDto
        {
            CourseID = course.CourseID,
            CourseName = course.CourseName,
            Description = course.Description
        }).ToList();
    }
}
