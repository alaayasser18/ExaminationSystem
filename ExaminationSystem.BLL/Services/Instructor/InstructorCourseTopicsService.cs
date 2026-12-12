using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for retrieving course topics assigned to an instructor's course.
/// </summary>
public sealed class InstructorCourseTopicsService : IInstructorCourseTopicsService
{
    private readonly IInstructorCourseTopicsRepository _topicsRepository;

    public InstructorCourseTopicsService(IInstructorCourseTopicsRepository topicsRepository)
    {
        _topicsRepository = topicsRepository;
    }

    /// <inheritdoc />
    public async Task<InstructorWorkspaceResult<InstructorCourseTopicsResponseDto>> GetCourseTopicsAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        if (instructorId <= 0 || courseId <= 0)
        {
            return InstructorWorkspaceResult<InstructorCourseTopicsResponseDto>.InvalidRequest(
                "InstructorId and CourseId must be positive integers.");
        }

        var queryResult = await _topicsRepository.GetCourseTopicsAsync(instructorId, courseId, cancellationToken);
        if (queryResult.Status != CourseTopicsQueryStatus.Success || queryResult.Data is null)
        {
            return queryResult.Status switch
            {
                CourseTopicsQueryStatus.Forbidden => InstructorWorkspaceResult<InstructorCourseTopicsResponseDto>.Forbidden(
                    queryResult.ErrorMessage ?? "This course is not assigned to the specified instructor."),
                CourseTopicsQueryStatus.NotFound => InstructorWorkspaceResult<InstructorCourseTopicsResponseDto>.NotFound(
                    queryResult.ErrorMessage ?? "Resource not found."),
                _ => throw new InvalidOperationException($"Unexpected course topics status: {queryResult.Status}")
            };
        }

        var topics = queryResult.Data.Topics
            .Select(t => new InstructorTopicItemDto
            {
                TopicId = t.TopicID,
                TopicName = t.TopicName
            })
            .ToList();

        return InstructorWorkspaceResult<InstructorCourseTopicsResponseDto>.Success(
            new InstructorCourseTopicsResponseDto
            {
                CourseId = queryResult.Data.CourseID,
                TotalTopics = topics.Count,
                Topics = topics
            });
    }
}
