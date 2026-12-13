using ExaminationSystem.BLL.Interfaces.Student;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.API.Controllers.Student;

/// <summary>
/// Shared base controller for Student API endpoints, mapping typed service outcomes to HTTP responses.
/// </summary>
[ApiController]
public abstract class StudentControllerBase : ControllerBase
{
    protected IActionResult MapResult<T>(StudentServiceResult<T> result, Func<T, IActionResult> onSuccess) =>
        result.Status switch
        {
            StudentServiceStatus.Success => onSuccess(result.Data!),
            StudentServiceStatus.InvalidRequest => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: result.ErrorMessage),
            StudentServiceStatus.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: result.ErrorMessage),
            StudentServiceStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Resource not found",
                detail: result.ErrorMessage),
            StudentServiceStatus.Conflict => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: result.ErrorMessage),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request.")
        };
}
