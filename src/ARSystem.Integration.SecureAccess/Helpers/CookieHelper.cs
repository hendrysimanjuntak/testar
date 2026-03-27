using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Helpers
{
    public static class CookieHelper
    {
        public static void AttachAccessTokenCookie(
            HttpContext context,
            string jwtToken)
        {
            var cookieName = ConfigHelper
                .GetAccessTokenCookieName();
            var cookieDomain = ConfigHelper
                .GetAccessTokenCookieDomain();

            var lifetimeInMinutes = ConfigHelper
                .GetAccessTokenCookieLifetimeInMinutes();

            var secure = true;
            var sameSiteMode = SameSiteMode.None;

            if (!ConfigHelper.IsProduction())
            {
                secure = false;
                sameSiteMode = SameSiteMode.Strict;
            }

            context.Response.Cookies.Append(cookieName, jwtToken, new CookieOptions
            {
                Domain = cookieDomain,
                Path = "/",
                HttpOnly = true,
                Secure = secure,
                SameSite = sameSiteMode,
                Expires = DateTime.UtcNow.AddMinutes(lifetimeInMinutes)
            });
        }

        public static void DetachAccessTokenCookie(
            HttpContext context)
        {
            var cookieName = ConfigHelper
                .GetAccessTokenCookieName();
            var cookieDomain = ConfigHelper
                .GetAccessTokenCookieDomain();

            var secure = true;
            var sameSiteMode = SameSiteMode.None;

            if (!ConfigHelper.IsProduction())
            {
                secure = false;
                sameSiteMode = SameSiteMode.Strict;
            }

            context.Response.Cookies.Delete(cookieName, new CookieOptions
            {
                Domain = cookieDomain,
                Path = "/",
                HttpOnly = true,
                Secure = secure,
                SameSite = sameSiteMode,
                Expires = DateTime.UtcNow.AddDays(-1)
            });
        }


        public static void AttachRefreshTokenCookie(
            HttpContext context,
            string refreshToken)
        {
            var cookieName = ConfigHelper
                .GetRefreshTokenCookieName();
            var cookieDomain = ConfigHelper
                .GetRefreshTokenCookieDomain();

            var lifetimeInMinutes = ConfigHelper
                .GetRefreshTokenCookieLifetimeInMinutes();

            var secure = true;
            var sameSiteMode = SameSiteMode.None;

            if (!ConfigHelper.IsProduction())
            {
                secure = false;
                sameSiteMode = SameSiteMode.Strict;
            }

            context.Response.Cookies.Append(cookieName, refreshToken, new CookieOptions
            {
                Domain = cookieDomain,
                Path = "/",
                HttpOnly = true,
                Secure = secure,
                SameSite = sameSiteMode,
                Expires = DateTime.UtcNow.AddMinutes(lifetimeInMinutes)
            });
        }

        public static void DetachRefreshTokenCookie(
            HttpContext context)
        {
            var cookieName = ConfigHelper
                .GetRefreshTokenCookieName();
            var cookieDomain = ConfigHelper
                .GetRefreshTokenCookieDomain();

            var secure = true;
            var sameSiteMode = SameSiteMode.None;

            if (!ConfigHelper.IsProduction())
            {
                secure = false;
                sameSiteMode = SameSiteMode.Strict;
            }

            context.Response.Cookies.Delete(cookieName, new CookieOptions
            {
                Domain = cookieDomain,
                Path = "/",
                HttpOnly = true,
                Secure = secure,
                SameSite = sameSiteMode,
                Expires = DateTime.UtcNow.AddDays(-1)
            });
        }

        public static string GetCookieByName(
            HttpContext context,
            string cookieName)
        {
            return context.Request.Cookies[cookieName] ?? "";
        }
    }

}
