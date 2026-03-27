using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using ARSystem.Application.Security;
using ARSystem.Integration.SecureAccess.Services.User;

namespace ARSystem.Web.Middleware
{
    public class TokenValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAccountService accountService)
        {
            if (context.User.Identity.IsAuthenticated)
            {
                var token = context.User.FindFirst(CustomClaimTypes.UserToken)?.Value;

                if (!string.IsNullOrEmpty(token))
                {
                    var isValid = await accountService.ValidateTokenAsync(token);
                    if (isValid == null)
                    {
                        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                        var returnUrl = context.Request.Path + context.Request.QueryString;
                        var loginUrl = $"/Account/Login?expired=true&returnUrl={Uri.EscapeDataString(returnUrl)}";
                        context.Response.Redirect(loginUrl);
                        return;
                    }
                }
                else
                {
                    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                    var returnUrl = context.Request.Path + context.Request.QueryString;
                    var loginUrl = $"/Account/Login?expired=true&returnUrl={Uri.EscapeDataString(returnUrl)}";
                    context.Response.Redirect(loginUrl);
                    return;
                }
            }

            await _next(context);
        }
    }


}
