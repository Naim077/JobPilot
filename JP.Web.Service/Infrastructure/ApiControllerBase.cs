using System.Net;
using JP.Facade.Common;
using JP.DataAccess.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Infrastructure;

[ApiController]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid CurrentUserId
    {
        get
        {
            var currentUser = HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
            return currentUser.UserId
                ?? throw new UnauthorizedAccessException("Authenticated user identifier is missing.");
        }
    }

    protected IPAddress? CurrentIpAddress => HttpContext.Connection.RemoteIpAddress;

    protected DateOnly CurrentLocalDay => DateOnly.FromDateTime(DateTime.UtcNow);

    protected ActionResult<T> FromFacadeResult<T>(FacadeResult<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return MapFailure(result);
    }

    protected IActionResult FromFacadeResult(FacadeResult result)
    {
        if (result.IsSuccess)
            return NoContent();

        return MapFailure(result);
    }

    protected ActionResult<T> CreatedFromFacadeResult<T>(FacadeResult<T> result, string actionName, Func<T, object> routeValuesFactory)
    {
        if (result.IsSuccess && result.Value is not null)
            return CreatedAtAction(actionName, routeValuesFactory(result.Value), result.Value);

        return MapFailure(result);
    }

    private ObjectResult MapFailure(FacadeResult result)
    {
        var error = result.Error;
        var errorCode = error?.Code ?? FacadeErrorCode.None;
        var (statusCode, title) = errorCode switch
        {
            FacadeErrorCode.ValidationFailed => (StatusCodes.Status400BadRequest, "Validation Failed"),
            FacadeErrorCode.NotFound => (StatusCodes.Status404NotFound, "Resource Not Found"),
            FacadeErrorCode.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            FacadeErrorCode.Duplicate => (StatusCodes.Status409Conflict, "Duplicate Resource"),
            FacadeErrorCode.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden"),
            FacadeErrorCode.CompanyBlocked => (StatusCodes.Status403Forbidden, "Company Blocked"),
            FacadeErrorCode.InvalidStateTransition => (StatusCodes.Status422UnprocessableEntity, "Invalid State Transition"),
            FacadeErrorCode.UnverifiedClaims => (StatusCodes.Status422UnprocessableEntity, "Unverified Claims Require Approval"),
            FacadeErrorCode.DailyCapReached => (StatusCodes.Status429TooManyRequests, "Daily Cap Reached"),
            FacadeErrorCode.AutomationPaused => (StatusCodes.Status503ServiceUnavailable, "Automation Paused"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected Error")
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = error?.Message,
            Instance = HttpContext.Request.Path
        };
        problem.Extensions["errorCode"] = errorCode.ToString();

        if (error?.ValidationErrors is { Count: > 0 } validationErrors)
            problem.Extensions["errors"] = validationErrors;

        return StatusCode(statusCode, problem);
    }
}
