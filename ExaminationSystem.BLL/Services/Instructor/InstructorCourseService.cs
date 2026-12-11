using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Shared;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for retrieving courses assigned to an instructor.
/// </summary>
public sealed class InstructorCourseService : IInstructorCourseService
{
    private readonly IInstructorCourseRepository _instructorCourseRepository;
    private readonly ICourseRepository _courseRepository;

    public InstructorCourseService(
        IInstructorCourseRepository instructorCourseRepository,
        ICourseRepository courseRepository)
    {
        _instructorCourseRepository = instructorCourseRepository;
        _courseRepository = courseRepository;
    }

    /// <inheritdoc />
    public async Task<InstructorCoursesResult> GetCoursesByInstructorIdAsync(
        int instructorId,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0)
        {
            return InstructorCoursesResult.InvalidRequest("InstructorId must be greater than zero.");
        }

        var assignedCourses = await _instructorCourseRepository.GetByInstructorIdAsync(instructorId, cancellationToken);
        if (assignedCourses is null)
        {
            return InstructorCoursesResult.NotFound("The specified instructor does not exist.");
        }

        // Return early when an existing instructor has no assigned courses (avoids a second DB call).
        if (assignedCourses.Count == 0)
        {
            return InstructorCoursesResult.Success([]);
        }

        // Fetch all course descriptions in one shared SP call to avoid N+1 queries.
        var allCourses = await _courseRepository.GetAllAsync(cancellationToken);
        var courseLookup = allCourses.ToDictionary(course => course.CourseID);

        var response = new List<InstructorCourseResponseDto>(assignedCourses.Count);
        foreach (var summary in assignedCourses)
        {
            if (!courseLookup.TryGetValue(summary.CourseID, out var courseDetails))
            {
                throw new InvalidOperationException(
                    $"Course details for CourseID {summary.CourseID} were not found.");
            }

            response.Add(new InstructorCourseResponseDto
            {
                CourseId = summary.CourseID,
                CourseName = summary.CourseName,
                Description = courseDetails.Description,
                NumberOfStudents = summary.NumberOfStudents
            });
        }

        return InstructorCoursesResult.Success(response);
    }
}
