using ExaminationSystem.Models.ReadModels;

namespace ExaminationSystem.DAL.Interfaces.Instructor;

/// <summary>
/// Data access contract for retrieving courses assigned to an instructor.
/// </summary>
public interface IInstructorCourseRepository
{
    /// <summary>
    /// Retrieves courses assigned to the specified instructor using <c>dbo.sp_Report_Instructor_Courses</c>.
    /// </summary>
    /// <param name="instructorId">The instructor identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>
    /// A read-only list of <see cref="InstructorCourseSummary"/> items ordered by CourseName,
    /// or <c>null</c> if the instructor does not exist (SQL error 50042).
    /// </returns>
    Task<IReadOnlyList<InstructorCourseSummary>?> GetByInstructorIdAsync(
        int instructorId,
        CancellationToken cancellationToken = default);
}
