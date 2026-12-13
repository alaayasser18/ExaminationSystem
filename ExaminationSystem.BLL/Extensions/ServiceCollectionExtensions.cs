using ExaminationSystem.BLL.Interfaces.Instructor;
using ExaminationSystem.BLL.Interfaces.Shared;
using ExaminationSystem.BLL.Interfaces.Student;
using ExaminationSystem.BLL.Services.Instructor;
using ExaminationSystem.BLL.Services.Shared;
using ExaminationSystem.BLL.Services.Student;
using Microsoft.Extensions.DependencyInjection;

namespace ExaminationSystem.BLL.Extensions;

/// <summary>
/// Dependency injection registration extensions for the Business Logic Layer (BLL).
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Business Logic Layer services.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IInstructorAuthService, InstructorAuthService>();
        services.AddScoped<IInstructorCourseService, InstructorCourseService>();
        services.AddScoped<IInstructorCourseWorkspaceService, InstructorCourseWorkspaceService>();
        services.AddScoped<IInstructorStudentAnswersService, InstructorStudentAnswersService>();
        services.AddScoped<IInstructorExamsService, InstructorExamsService>();
        services.AddScoped<IInstructorQuestionBankService, InstructorQuestionBankService>();
        services.AddScoped<IInstructorCourseTopicsService, InstructorCourseTopicsService>();

        services.AddScoped<IStudentAuthService, StudentAuthService>();
        services.AddScoped<IStudentCoursesService, StudentCoursesService>();
        services.AddScoped<IStudentExamsService, StudentExamsService>();
        services.AddScoped<IStudentResultsService, StudentResultsService>();

        return services;
    }
}
