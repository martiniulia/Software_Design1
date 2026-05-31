using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using FlowerShop.Models;

namespace FlowerShop.Extensions;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ApiAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public string? Role { get; set; }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        var session = httpContext.Session;
        
        // Wait, ensure session is loaded
        await session.LoadAsync();

        var userId = session.GetInt32("UserId");
        if (userId == null)
        {
            context.Result = new JsonResult(new
            {
                success = false,
                error = new
                {
                    message = "Unauthorized. Please log in.",
                    code = ApiErrorCodes.UNAUTHORIZED,
                    timestamp = DateTime.UtcNow
                }
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        if (!string.IsNullOrEmpty(Role))
        {
            var userRole = session.GetString("UserRole");
            if (!string.Equals(userRole, Role, StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new JsonResult(new
                {
                    success = false,
                    error = new
                    {
                        message = "Forbidden. You do not have permission to access this resource.",
                        code = ApiErrorCodes.FORBIDDEN,
                        timestamp = DateTime.UtcNow
                    }
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
