using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.DAL.Interfaces.Shared;
using ExaminationSystem.DAL.Interfaces.Student;
using ExaminationSystem.DAL.Repositories.Instructor;
using ExaminationSystem.DAL.Repositories.Shared;
using ExaminationSystem.DAL.Repositories.Student;
using Microsoft.Extensions.DependencyInjection;

namespace ExaminationSystem.DAL.Extensions;

/// <summary>
/// Dependency injection registration extensions for the Data Access Layer (DAL).
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Data Access Layer services and database infrastructure.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddDataAccessServices(this IServiceCollection services)
    {
        // Singleton is safe because DbConnectionFactory only holds the connection string
        // and creates a fresh, short-lived SqlConnection per CreateConnectionAsync call.
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<IInstructorAuthRepository, InstructorAuthRepository>();
        services.AddScoped<IInstructorCourseRepository, InstructorCourseRepository>();
        services.AddScoped<IInstructorCourseWorkspaceRepository, InstructorCourseWorkspaceRepository>();
        services.AddScoped<IInstructorStudentAnswersRepository, InstructorStudentAnswersRepository>();
        services.AddScoped<IInstructorExamsRepository, InstructorExamsRepository>();
        services.AddScoped<IInstructorQuestionBankRepository, InstructorQuestionBankRepository>();
        services.AddScoped<IInstructorCourseTopicsRepository, InstructorCourseTopicsRepository>();

        services.AddScoped<IStudentAuthRepository, StudentAuthRepository>();
        services.AddScoped<IStudentCoursesRepository, StudentCoursesRepository>();
        services.AddScoped<IStudentExamsRepository, StudentExamsRepository>();
        services.AddScoped<IStudentResultsRepository, StudentResultsRepository>();

        return services;
    }
}
