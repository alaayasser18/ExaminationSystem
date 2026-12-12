using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Instructor;

/// <summary>
/// ADO.NET repository for instructor course workspace stored procedures.
/// </summary>
public sealed class InstructorCourseWorkspaceRepository : IInstructorCourseWorkspaceRepository
{
    private const string OverviewProcedureName = "dbo.sp_Instructor_Course_Overview";
    private const string StudentsGradesProcedureName = "dbo.sp_Instructor_Course_Students_Grades";
    private readonly IDbConnectionFactory _connectionFactory;

    public InstructorCourseWorkspaceRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<WorkspaceQueryResult<InstructorCourseOverview>> GetCourseOverviewAsync(
        int instructorId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(OverviewProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@InstructorID", SqlDbType.Int) { Value = instructorId });
        command.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });

        try
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return WorkspaceQueryResult<InstructorCourseOverview>.Failure(
                    WorkspaceQueryStatus.CourseNotFound,
                    "Course not found.");
            }

            var descriptionOrdinal = reader.GetOrdinal("Description");

            var overview = new InstructorCourseOverview
            {
                CourseID = reader.GetInt32(reader.GetOrdinal("CourseID")),
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                Description = reader.IsDBNull(descriptionOrdinal) ? null : reader.GetString(descriptionOrdinal),
                NumberOfStudents = reader.GetInt32(reader.GetOrdinal("NumberOfStudents")),
                NumberOfExams = reader.GetInt32(reader.GetOrdinal("NumberOfExams")),
                NumberOfQuestions = reader.GetInt32(reader.GetOrdinal("NumberOfQuestions"))
            };

            return WorkspaceQueryResult<InstructorCourseOverview>.Success(overview);
        }
        catch (SqlException ex) when (ex.Number is >= 52100 and <= 52104)
        {
            return MapKnownSqlError<InstructorCourseOverview>(ex.Number);
        }
    }

    /// <inheritdoc />
    public async Task<WorkspaceQueryResult<IReadOnlyList<InstructorCourseStudentGrade>>> GetCourseStudentsGradesAsync(
        int instructorId,
        int courseId,
        int? examId = null,
        CancellationToken cancellationToken = default)
    {
        var students = new List<InstructorCourseStudentGrade>();

        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(StudentsGradesProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@InstructorID", SqlDbType.Int) { Value = instructorId });
        command.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        command.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int)
        {
            Value = examId.HasValue ? examId.Value : DBNull.Value
        });

        try
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var studentIdOrd = reader.GetOrdinal("StudentID");
            var studentNameOrd = reader.GetOrdinal("StudentName");
            var emailOrd = reader.GetOrdinal("Email");
            var examIdOrd = reader.GetOrdinal("ExamID");
            var examTitleOrd = reader.GetOrdinal("ExamTitle");
            var startTimeOrd = reader.GetOrdinal("StartTime");
            var submitTimeOrd = reader.GetOrdinal("SubmitTime");
            var scoreOrd = reader.GetOrdinal("Score");
            var statusOrd = reader.GetOrdinal("Status");
            var resultOrd = reader.GetOrdinal("Result");

            while (await reader.ReadAsync(cancellationToken))
            {
                students.Add(new InstructorCourseStudentGrade
                {
                    StudentID = reader.GetInt32(studentIdOrd),
                    StudentName = reader.GetString(studentNameOrd),
                    Email = reader.GetString(emailOrd),
                    ExamID = reader.IsDBNull(examIdOrd) ? null : reader.GetInt32(examIdOrd),
                    ExamTitle = reader.IsDBNull(examTitleOrd) ? null : reader.GetString(examTitleOrd),
                    StartTime = reader.IsDBNull(startTimeOrd) ? null : reader.GetDateTime(startTimeOrd),
                    SubmitTime = reader.IsDBNull(submitTimeOrd) ? null : reader.GetDateTime(submitTimeOrd),
                    Score = reader.IsDBNull(scoreOrd) ? null : reader.GetDecimal(scoreOrd),
                    Status = reader.GetString(statusOrd),
                    Result = reader.IsDBNull(resultOrd) ? null : reader.GetString(resultOrd)
                });
            }

            return WorkspaceQueryResult<IReadOnlyList<InstructorCourseStudentGrade>>.Success(students);
        }
        catch (SqlException ex) when (ex.Number is >= 52100 and <= 52104)
        {
            return MapKnownSqlError<IReadOnlyList<InstructorCourseStudentGrade>>(ex.Number);
        }
    }

    private static WorkspaceQueryResult<T> MapKnownSqlError<T>(int sqlErrorNumber) => sqlErrorNumber switch
    {
        52100 => WorkspaceQueryResult<T>.Failure(WorkspaceQueryStatus.InvalidInput, "Invalid input ID."),
        52101 => WorkspaceQueryResult<T>.Failure(WorkspaceQueryStatus.InstructorNotFound, "The specified instructor does not exist."),
        52102 => WorkspaceQueryResult<T>.Failure(WorkspaceQueryStatus.CourseNotFound, "The specified course does not exist."),
        52103 => WorkspaceQueryResult<T>.Failure(WorkspaceQueryStatus.Forbidden, "This course is not assigned to the specified instructor."),
        52104 => WorkspaceQueryResult<T>.Failure(WorkspaceQueryStatus.ExamNotFound, "The specified exam was not found in this course."),
        _ => throw new InvalidOperationException($"Unexpected SQL error code {sqlErrorNumber} in workspace mapping.")
    };
}
