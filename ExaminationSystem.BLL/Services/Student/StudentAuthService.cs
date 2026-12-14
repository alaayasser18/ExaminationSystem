using ExaminationSystem.BLL.DTOs.Student.Requests;
using ExaminationSystem.BLL.DTOs.Student.Responses;
using ExaminationSystem.BLL.Interfaces.Student;
using ExaminationSystem.DAL.Interfaces.Shared;
using ExaminationSystem.DAL.Interfaces.Student;

namespace ExaminationSystem.BLL.Services.Student;

/// <summary>
/// Business service for student login identification and profile retrieval.
/// </summary>
public sealed class StudentAuthService : IStudentAuthService
{
    private const int MaxStudentNameLength = 100;
    private const string InvalidCredentialsMessage = "Invalid Student ID or name.";

    private readonly IStudentAuthRepository _studentAuthRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IBranchRepository _branchRepository;
    private readonly IStudentCoursesRepository _coursesRepository;
    private readonly IStudentResultsRepository _resultsRepository;

    public StudentAuthService(
        IStudentAuthRepository studentAuthRepository,
        IDepartmentRepository departmentRepository,
        IBranchRepository branchRepository,
        IStudentCoursesRepository coursesRepository,
        IStudentResultsRepository resultsRepository)
    {
        _studentAuthRepository = studentAuthRepository;
        _departmentRepository = departmentRepository;
        _branchRepository = branchRepository;
        _coursesRepository = coursesRepository;
        _resultsRepository = resultsRepository;
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentProfileResponseDto>> LoginAsync(
        StudentLoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return StudentServiceResult<StudentProfileResponseDto>.InvalidRequest("Request body is required.");
        }

        if (!request.StudentId.HasValue || request.StudentId.Value <= 0)
        {
            return StudentServiceResult<StudentProfileResponseDto>.InvalidRequest("StudentId must be a positive integer.");
        }

        if (string.IsNullOrWhiteSpace(request.StudentName))
        {
            return StudentServiceResult<StudentProfileResponseDto>.InvalidRequest(
                "StudentName is required and cannot be empty or whitespace.");
        }

        var trimmedName = request.StudentName.Trim();
        if (trimmedName.Length > MaxStudentNameLength)
        {
            return StudentServiceResult<StudentProfileResponseDto>.InvalidRequest(
                $"StudentName must not exceed {MaxStudentNameLength} characters after trimming.");
        }

        var student = await _studentAuthRepository.GetByIdAsync(request.StudentId.Value, cancellationToken);
        if (student is null || !string.Equals(student.StudentName.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase))
        {
            return StudentServiceResult<StudentProfileResponseDto>.NotFound(InvalidCredentialsMessage);
        }

        var (departmentName, branchId, branchName, branchLocation) =
            await LoadDepartmentAndBranchAsync(student.StudentID, student.DepartmentID, cancellationToken);

        return StudentServiceResult<StudentProfileResponseDto>.Success(new StudentProfileResponseDto
        {
            StudentId = student.StudentID,
            StudentName = student.StudentName,
            Email = student.Email,
            DepartmentId = student.DepartmentID,
            DepartmentName = departmentName,
            BranchId = branchId,
            BranchName = branchName,
            BranchLocation = branchLocation
        });
    }

    /// <inheritdoc />
    public async Task<StudentServiceResult<StudentFullProfileResponseDto>> GetProfileAsync(
        int studentId,
        CancellationToken cancellationToken = default)
    {
        if (studentId <= 0)
        {
            return StudentServiceResult<StudentFullProfileResponseDto>.InvalidRequest("StudentId must be a positive integer.");
        }

        var student = await _studentAuthRepository.GetByIdAsync(studentId, cancellationToken);
        if (student is null)
        {
            return StudentServiceResult<StudentFullProfileResponseDto>.NotFound("The specified student does not exist.");
        }

        var (departmentName, branchId, branchName, branchLocation) =
            await LoadDepartmentAndBranchAsync(student.StudentID, student.DepartmentID, cancellationToken);

        var coursesResult = await _coursesRepository.GetStudentCoursesAsync(studentId, cancellationToken);
        var resultsResult = await _resultsRepository.GetStudentResultsAsync(studentId, cancellationToken);

        var enrolledCoursesCount = coursesResult.Status == StudentQueryStatus.Success && coursesResult.Data is not null
            ? coursesResult.Data.Count
            : 0;

        var attempts = resultsResult.Status == StudentQueryStatus.Success && resultsResult.Data is not null
            ? resultsResult.Data
            : [];

        var completedScores = attempts
            .Where(a => a.SubmitTime.HasValue && a.Score.HasValue)
            .Select(a => a.Score!.Value)
            .ToList();

        decimal? averageScore = completedScores.Count == 0
            ? null
            : Math.Round(completedScores.Average(), 2, MidpointRounding.AwayFromZero);

        return StudentServiceResult<StudentFullProfileResponseDto>.Success(new StudentFullProfileResponseDto
        {
            StudentId = student.StudentID,
            StudentName = student.StudentName,
            Email = student.Email,
            DepartmentId = student.DepartmentID,
            DepartmentName = departmentName,
            BranchId = branchId,
            BranchName = branchName,
            BranchLocation = branchLocation,
            EnrolledCoursesCount = enrolledCoursesCount,
            TotalExamsTaken = attempts.Count,
            CompletedExamsCount = completedScores.Count,
            AverageScore = averageScore
        });
    }

    private async Task<(string DepartmentName, int BranchId, string BranchName, string? BranchLocation)>
        LoadDepartmentAndBranchAsync(int studentId, int departmentId, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(departmentId, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Department {departmentId} referenced by Student {studentId} was not found.");

        var branch = await _branchRepository.GetByIdAsync(department.BranchID, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Branch {department.BranchID} referenced by Department {department.DepartmentID} was not found.");

        return (department.DepartmentName, branch.BranchID, branch.BranchName, branch.BranchLocation);
    }
}
