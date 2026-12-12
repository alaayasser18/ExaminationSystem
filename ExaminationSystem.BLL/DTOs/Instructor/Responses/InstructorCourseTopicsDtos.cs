namespace ExaminationSystem.BLL.DTOs.Instructor.Responses;

public sealed class InstructorCourseTopicsResponseDto
{
    public int CourseId { get; set; }
    public int TotalTopics { get; set; }
    public IReadOnlyList<InstructorTopicItemDto> Topics { get; set; } = [];
}

public sealed class InstructorTopicItemDto
{
    public int TopicId { get; set; }
    public string TopicName { get; set; } = string.Empty;
}
