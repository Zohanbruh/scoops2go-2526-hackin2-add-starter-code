using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace api.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireAuthAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var externalUserId = context.HttpContext.Items["UserId"] as string;

        // Reject when middleware did not validate a token
        if (string.IsNullOrWhiteSpace(externalUserId))
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Authentication required" });
        }
    }
}
