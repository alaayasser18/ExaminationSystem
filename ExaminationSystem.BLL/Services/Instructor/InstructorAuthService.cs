using ExaminationSystem.BLL.DTOs.Instructor.Requests;
using ExaminationSystem.BLL.DTOs.Instructor.Responses;
using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Shared;

namespace ExaminationSystem.BLL.Services.Instructor;

/// <summary>
/// Business service for instructor identification by ID and name, enriched with department and branch profile details.
/// </summary>
public sealed class InstructorAuthService : IInstructorAuthService
{
    private const int MaxInstructorNameLength = 100;
    private const string InvalidCredentialsMessage = "Invalid Instructor ID or name.";
    private readonly IInstructorAuthRepository _instructorAuthRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IBranchRepository _branchRepository;

    public InstructorAuthService(
        IInstructorAuthRepository instructorAuthRepository,
        IDepartmentRepository departmentRepository,
        IBranchRepository branchRepository)
    {
        _instructorAuthRepository = instructorAuthRepository;
        _departmentRepository = departmentRepository;
        _branchRepository = branchRepository;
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

        if (!request.InstructorId.HasValue || request.InstructorId.Value <= 0)
        {
            return InstructorLoginResult.InvalidRequest("InstructorId must be a positive integer.");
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

        var matches = await _instructorAuthRepository.GetByNameAsync(trimmedName, cancellationToken);
        var matched = matches.FirstOrDefault(i => i.InstructorID == request.InstructorId.Value);

        if (matched is null)
        {
            return InstructorLoginResult.NotFound(InvalidCredentialsMessage);
        }

        var department = await _departmentRepository.GetByIdAsync(matched.DepartmentID, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Department {matched.DepartmentID} referenced by Instructor {matched.InstructorID} was not found.");

        var branch = await _branchRepository.GetByIdAsync(department.BranchID, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Branch {department.BranchID} referenced by Department {department.DepartmentID} was not found.");

        return InstructorLoginResult.Success(new InstructorLoginResponseDto
        {
            InstructorId = matched.InstructorID,
            InstructorName = matched.InstructorName,
            DepartmentId = department.DepartmentID,
            DepartmentName = department.DepartmentName,
            BranchId = branch.BranchID,
            BranchName = branch.BranchName
        });
    }
}
