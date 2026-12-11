using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for name-based instructor identification.
/// </summary>
public sealed class InstructorAuthService : IInstructorAuthService
{
    private const int MaxInstructorNameLength = 100;
    private readonly IInstructorAuthRepository _instructorAuthRepository;

    public InstructorAuthService(IInstructorAuthRepository instructorAuthRepository)
    {
        _instructorAuthRepository = instructorAuthRepository;
    }

    /// <inheritdoc />
    public async Task<InstructorLoginResult> LoginAsync(
        InstructorLoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return InstructorLoginResult.InvalidRequest("Request body is required.");
        }

        if (string.IsNullOrWhiteSpace(request.InstructorName))
        {
            return InstructorLoginResult.InvalidRequest("InstructorName is required and cannot be empty or whitespace.");
        }

        var trimmedName = request.InstructorName.Trim();
        if (trimmedName.Length > MaxInstructorNameLength)
        {
            return InstructorLoginResult.InvalidRequest(
                $"InstructorName must not exceed {MaxInstructorNameLength} characters after trimming.");
        }

        if (request.InstructorId.HasValue && request.InstructorId.Value <= 0)
        {
            return InstructorLoginResult.InvalidRequest("InstructorId must be greater than zero when provided.");
        }

        var matches = await _instructorAuthRepository.GetByNameAsync(trimmedName, cancellationToken);
        if (matches.Count == 0)
        {
            return InstructorLoginResult.NotFound("No instructor matching the specified name was found.");
        }

        if (request.InstructorId.HasValue)
        {
            // Disambiguate strictly within the records returned by the name-based stored procedure.
            var selected = matches.FirstOrDefault(i => i.InstructorID == request.InstructorId.Value);
            if (selected is null)
            {
                return InstructorLoginResult.NotFound(
                    "No instructor matching both the specified name and InstructorId was found.");
            }

            return InstructorLoginResult.Success(MapToDto(selected));
        }

        if (matches.Count == 1)
        {
            return InstructorLoginResult.Success(MapToDto(matches[0]));
        }

        var candidates = matches.Select(MapToDto).ToList();
        return InstructorLoginResult.Ambiguous(candidates);
    }

    private static InstructorLoginResponseDto MapToDto(Models.Entities.Instructor instructor) => new()
    {
        InstructorId = instructor.InstructorID,
        InstructorName = instructor.InstructorName,
        DepartmentId = instructor.DepartmentID
    };
}
