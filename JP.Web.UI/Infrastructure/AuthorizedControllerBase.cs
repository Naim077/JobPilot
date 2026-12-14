using System.Net;
using System.Security.Claims;
using JP.Facade.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Infrastructure;

[Authorize]
public abstract class AuthorizedControllerBase : Controller
{
    protected Guid CurrentUserId
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(raw, out var id))
                throw new InvalidOperationException("Authenticated user does not have a valid Guid identifier.");
            return id;
        }
    }

    protected IPAddress? CurrentIpAddress => HttpContext.Connection.RemoteIpAddress;

    protected DateOnly CurrentLocalDay => DateOnly.FromDateTime(DateTime.UtcNow);

    protected void ApplyFacadeErrors(FacadeResult result)
    {
        if (result.IsSuccess || result.Error is null)
            return;

        if (result.Error.ValidationErrors is { Count: > 0 })
        {
            foreach (var ve in result.Error.ValidationErrors)
            {
                ModelState.AddModelError(ve.Field, ve.Message);
            }
        }
        else
        {
            ModelState.AddModelError(string.Empty, result.Error.Message);
        }
    }

    protected void SetSuccessToast(string message) => TempData["ToastSuccess"] = message;

    protected void SetErrorToast(string message) => TempData["ToastError"] = message;

    protected void SetErrorToast(FacadeResult result)
    {
        if (result.Error is null)
        {
            TempData["ToastError"] = "Operation failed.";
            return;
        }

        if (result.Error.ValidationErrors is { Count: > 0 })
        {
            var details = string.Join(" ", result.Error.ValidationErrors.Select(v => v.Message));
            TempData["ToastError"] = $"{result.Error.Message} {details}";
        }
        else
        {
            TempData["ToastError"] = result.Error.Message;
        }
    }
}
