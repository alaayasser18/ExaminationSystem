namespace ExaminationSystem.BLL.DTOs.Student.Responses;

/// <summary>
/// Response DTO representing the topics of a student's enrolled course.
/// </summary>
public sealed class StudentCourseTopicsResponseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int TotalTopics { get; set; }
    public IReadOnlyList<StudentCourseTopicItemDto> Topics { get; set; } = [];
}

public sealed class StudentCourseTopicItemDto
{
    public int TopicId { get; set; }
    public string TopicName { get; set; } = string.Empty;
}
