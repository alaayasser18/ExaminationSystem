namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

/// <summary>
/// Outcome status for retrieving an instructor's assigned courses.
/// </summary>
public enum InstructorCoursesStatus
{
    Success,
    InvalidRequest,
    NotFound
}

/// <summary>
/// Typed business outcome for <see cref="Interfaces.Instructor.IInstructorCourseService.GetCoursesByInstructorIdAsync"/>.
/// </summary>
public sealed class InstructorCoursesResult
{
    public InstructorCoursesStatus Status { get; private init; }
    public IReadOnlyList<InstructorCourseResponseDto> Courses { get; private init; } = [];
    public string? ErrorMessage { get; private init; }

    public static InstructorCoursesResult Success(IReadOnlyList<InstructorCourseResponseDto> courses) => new()
    {
        Status = InstructorCoursesStatus.Success,
        Courses = courses
    };

    public static InstructorCoursesResult InvalidRequest(string errorMessage) => new()
    {
        Status = InstructorCoursesStatus.InvalidRequest,
        ErrorMessage = errorMessage
    };

    public static InstructorCoursesResult NotFound(string errorMessage) => new()
    {
        Status = InstructorCoursesStatus.NotFound,
        ErrorMessage = errorMessage
    };
}
