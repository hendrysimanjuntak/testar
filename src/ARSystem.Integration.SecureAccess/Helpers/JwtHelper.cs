using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Helpers
{
    public class JwtHelper
    {
        public static bool IsJwtExpired(string? token)
        {
            if (token == null) return true;

            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token)) return true;

            var jwt = handler.ReadJwtToken(token);

            return jwt.ValidTo < DateTime.UtcNow;
        }

        public static void RedirectToLogin(HttpContext context, string redirectBaseUrl, bool isLoginPage = false)
        {
            //if (!ConfigHelper.IsProduction())
            //{
            //    if (!isLoginPage)
            //        context.Response.Redirect("/Login");
            //}
            //else
            //{
                var requestedPath = context.Request.Path;
                var requestedQuery = context.Request.QueryString;

                CookieHelper
                    .DetachAccessTokenCookie(context);
                CookieHelper
                    .DetachRefreshTokenCookie(context);

                if (requestedPath.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode =
                        StatusCodes.Status401Unauthorized;
                }
                else
                {
                    var callbackUrl = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}";
                    var redirectUrl = $"{redirectBaseUrl}?redirectUrl={Uri.EscapeDataString(callbackUrl)}";

                    context.Response.Redirect(redirectUrl);
                }
            //}
        }
    }

}
