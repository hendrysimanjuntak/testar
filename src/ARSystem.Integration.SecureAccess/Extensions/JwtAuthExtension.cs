using ARSystem.Integration.SecureAccess.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Extensions
{
    public static class JwtAuthExtension
    {
        public static void AddJwtAuthConfig(
            this IServiceCollection services,
            IConfiguration config)
        {
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    var secret = config["Auth:Jwt:Secret"] ?? "";
                    var issuer = config["Auth:Jwt:Issuer"] ?? "";
                    var audience = config["Auth:Jwt:Audience"] ?? "";
                    var accessTokenCookieName = config["Auth:Jwt:CookieName"] ?? "SharedAccessToken";
                    var loginRedirect = config["Auth:LoginRedirect"] ?? "";

                    var key = Encoding.UTF8.GetBytes(secret);

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),

                        ValidateIssuer = true,
                        ValidIssuer = issuer,

                        ValidateAudience = true,
                        ValidAudience = audience,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(0), // Strict expiration

                        // Mapping agar User.Identity.Name terisi otomatis
                        NameClaimType = "unique_name",
                        RoleClaimType = "role"
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            // 1. Cek Header
                            var accessTokenOnHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(accessTokenOnHeader) && accessTokenOnHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                            {
                                context.Token = accessTokenOnHeader.Substring("Bearer ".Length).Trim();
                                return Task.CompletedTask;
                            }

                            // 2. Cek Cookie
                            var accessTokenOnCookie = context.Request.Cookies[accessTokenCookieName];
                            if (!string.IsNullOrEmpty(accessTokenOnCookie))
                            {
                                context.Token = accessTokenOnCookie;
                            }

                            return Task.CompletedTask;
                        },

                        OnTokenValidated = context =>
                        {
                            // LOGIC PENTING: Mapping SID ke UserToken
                            var claimsIdentity = context.Principal.Identity as ClaimsIdentity;
                            if (claimsIdentity != null)
                            {
                                // Cari claim SID (standar SOAP/WS)
                                var sidClaim = context.Principal.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid")
                                            ?? context.Principal.FindFirst(ClaimTypes.Sid);

                                if (sidClaim != null)
                                {
                                    // Tambahkan sebagai 'UserToken' agar ActionTokenFilter mudah membacanya
                                    if (!claimsIdentity.HasClaim(c => c.Type == "UserToken"))
                                    {
                                        claimsIdentity.AddClaim(new Claim("UserToken", sidClaim.Value));
                                    }
                                }
                            }
                            return Task.CompletedTask;
                        },

                        OnChallenge = context =>
                        {
                            context.HandleResponse();
                            JwtHelper.RedirectToLogin(context.HttpContext, loginRedirect);
                            return Task.CompletedTask;
                        }
                    };
                });
        }
    }
}
