using ARSystem.Integration.SecureAccess.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SecureAccessService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Middlewares
{
    public class JwtRefreshMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;

        public JwtRefreshMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        // Inject AuthenticationClient DI SINI (Method Injection)
        public async Task InvokeAsync(HttpContext context, Authentication.AuthenticationClient authClient)
        {
            var accessTokenName = _config["Auth:Jwt:CookieName"] ?? "SharedAccessToken";
            var refreshTokenName = _config["Auth:Jwt:RefreshTokenCookieName"] ?? "SharedRefreshToken";

            var accessToken = context.Request.Cookies[accessTokenName];
            var refreshToken = context.Request.Cookies[refreshTokenName];

            // 1. Validasi Awal: Harus punya Refresh Token
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                // 2. Cek Expiry Access Token
                if (string.IsNullOrEmpty(accessToken) || JwtHelper.IsJwtExpired(accessToken))
                {
                    try
                    {
                        // 3. Request Token Baru ke Server (gRPC)
                        var request = new SSORefreshAccessTokenRequest
                        {
                            RefreshToken = refreshToken
                        };

                        var response = await authClient.SSORefreshAccessTokenAsync(request);

                        if (response.IsSuccess)
                        {
                            // 4. Update Token Baru di Cookie & Header
                            string newAccessToken = response.NewAccessToken;

                            // Update Cookie Browser
                            CookieHelper.AttachAccessTokenCookie(context, newAccessToken);

                            // PENTING: Update Header Request saat ini
                            // Agar langkah selanjutnya (Authentication Middleware) membaca token BARU ini
                            if (context.Request.Headers.ContainsKey("Authorization"))
                            {
                                context.Request.Headers["Authorization"] = "Bearer " + newAccessToken;
                            }
                            else
                            {
                                context.Request.Headers.Append("Authorization", "Bearer " + newAccessToken);
                            }

                            // Update juga variable cookie di request object (opsional, untuk safety)
                            // context.Request.Cookies.Append(accessTokenName, newAccessToken);
                        }
                    }
                    catch
                    {
                        // Jika server mati atau refresh token invalid, biarkan lanjut.
                        // Nanti Auth Middleware akan return 401.
                    }
                }
            }

            await _next(context);
        }
    }
}
