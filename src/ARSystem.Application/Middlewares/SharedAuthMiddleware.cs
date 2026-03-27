using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.Master;
using ARSystem.Application.Security;
using ARSystem.Integration.SecureAccess.Helpers;
using ARSystem.Integration.SecureAccess.Services.User;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging; // Tambahkan ini
using SecureAccessService;
using SecureAccessServiceReference;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ARSystem.Application.Middleware
{
    public class SharedAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly ILogger<SharedAuthMiddleware> _logger;

        public SharedAuthMiddleware(RequestDelegate next, IConfiguration config, ILogger<SharedAuthMiddleware> logger)
        {
            _next = next;
            _config = config;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context,
                                        IAccountService accountService,          // Service Cek Token
                                        IAccessService accessService,            // Service Menu
                                        IUserCompanyGroupService companyService, // Service Company
                                        IUserProfileService userProfileService,  // Service Profile
                                        IRedisCacheService redisService,         // Redis
                                        Authentication.AuthenticationClient authClient, // gRPC Client untuk Refresh
                                        Access.AccessClient accessClient //call new menu
        )
        {
            // 1. Cek apakah User Login (Claims Identity terisi)
            if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
            {
                // A. AMBIL DATA PENTING
                // Ambil UserID (NIK) dari Claims. Ini ID yang stabil, tidak berubah walau token refresh.
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                             ?? context.User.FindFirst("nameid")?.Value;

                // Ambil Application ID dari Config (Untuk Redis Key Unik)
                string appIdStr = _config["ApplicationInfo:ApplicationID"] ?? "0";

                // Ambil Raw Access Token dari Cookie untuk Validasi
                string accessTokenName = _config["Auth:Jwt:CookieName"] ?? "Access-Token";
                string rawAccessToken = context.Request.Cookies[accessTokenName];

                // Fallback: Ambil dari Header jika Cookie kosong (untuk support API Call non-browser)
                if (string.IsNullOrEmpty(rawAccessToken))
                {
                    string authHeader = context.Request.Headers["Authorization"];
                    if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    {
                        rawAccessToken = authHeader.Substring("Bearer ".Length).Trim();
                    }
                }

                // B. PROSES UTAMA (Hanya jika Token & UserID ada)
                if (!string.IsNullOrEmpty(rawAccessToken) && !string.IsNullOrEmpty(userId))
                {
                    // Token yang akan kita pakai untuk validasi & request data
                    string tokenToUse = rawAccessToken;
                    bool isTokenRefreshed = false;

                    // 2. VALIDASI TOKEN KE SERVER (RPC)
                    string refreshTokenName = _config["Auth:Jwt:RefreshTokenCookieName"] ?? "Refresh-Token";
                    string refreshToken = context.Request.Cookies[refreshTokenName];

                    bool isTokenValid = await accountService.CheckUserTokenAsync(refreshToken);

                    // === 3. RESCUE REFRESH LOGIC (Jika Token Expired) ===
                    if (!isTokenValid)
                    {
                        // _logger.LogWarning($"[SharedAuth] Token expired/invalid for User {userId}. Attempting Rescue Refresh...");

                        // Ambil Refresh Token dari Cookie
                        

                        if (!string.IsNullOrEmpty(refreshToken))
                        {
                            try
                            {
                                // Panggil gRPC SSO Refresh
                                var refreshRequest = new SSORefreshAccessTokenRequest { RefreshToken = refreshToken };
                                var refreshResponse = await authClient.SSORefreshAccessTokenAsync(refreshRequest);

                                if (refreshResponse.IsSuccess)
                                {
                                    // Refresh BERHASIL
                                    tokenToUse = refreshResponse.NewAccessToken; // Update token untuk dipakai di langkah selanjutnya
                                    isTokenRefreshed = true;

                                    // Update Cookie di Browser (Penting: CookieHelper harus sudah fix Secure/HostOnly)
                                    CookieHelper.AttachAccessTokenCookie(context, tokenToUse);

                                    context.Items["Shared_Latest_Token"] = tokenToUse;

                                    try
                                    {
                                        var handler = new JwtSecurityTokenHandler();
                                        var jwtToken = handler.ReadJwtToken(tokenToUse);

                                        var claims = jwtToken.Claims.ToList();

                                        var nameIdClaim = claims.FirstOrDefault(c => c.Type == "nameid" || c.Type == ClaimTypes.NameIdentifier);
                                        if (nameIdClaim != null)
                                        {
                                            if (!claims.Any(c => c.Type == ClaimTypes.NameIdentifier))
                                            {
                                                claims.Add(new Claim(ClaimTypes.NameIdentifier, nameIdClaim.Value));
                                            }
                                        }

                                        var identity = new ClaimsIdentity(claims, "Bearer", "unique_name", "role");

                                        // PENTING: Pastikan Claim 'urn:userprofile:usertoken' ada jika ActionTokenFilter membutuhkannya
                                        // Biasanya JWT handler mapping otomatis, tapi kita pastikan UserToken masuk
                                        if (!identity.HasClaim(c => c.Type == CustomClaimTypes.UserToken) &&
                                                    !identity.HasClaim(c => c.Type == "urn:userprofile:usertoken"))
                                        {
                                            identity.AddClaim(new Claim("urn:userprofile:usertoken", tokenToUse));
                                            identity.AddClaim(new Claim(CustomClaimTypes.UserToken, tokenToUse));
                                        }

                                        // Set User Principal Baru yang Hidup
                                        context.User = new ClaimsPrincipal(identity);

                                        userId = context.User.FindFirst("nameid")?.Value;
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError(ex, "[SharedAuth] Gagal update Context.User setelah refresh.");
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "[SharedAuth] Rescue Refresh Failed (Exception).");
                            }
                        }

                        // Jika setelah dicoba refresh tetap gagal, redirect login
                        if (!isTokenRefreshed && !isTokenValid)
                        {
                            await HandleUnauthorized(context);
                            return;
                        }
                    }

                    // === 5. HYDRATION (LOAD DATA KE REDIS) ===
                    // MENGGUNAKAN STABLE KEY: {Prefix}:{AppID}:{UserID}

                    string redisKeyMenu = $"UserMenu:{appIdStr}:{userId}";
                    string redisKeyProfile = $"UserProfile:{appIdStr}:{userId}";
                    string redisKeyCompany = $"UserCompany:{appIdStr}:{userId}";

                    // Cek apakah data sudah ada di Redis?
                    // Kita cukup cek salah satu (misal Menu), kalau kosong asumsi semua perlu reload
                    var cachedMenu = await redisService.GetAsync<vwUserMenuNew[]>(redisKeyMenu);

                    if (cachedMenu == null)
                    {
                        try
                        {
                            int appId = int.Parse(appIdStr);

                            // A. Load Menu (Butuh Token & AppID)

                            //var userMenu = await accessService.GetMenuToListFilteredByUserNewAsync(tokenToUse, appId);
                            var userMenu = await accessService.GetMenuToListFilteredByUserNewAsync(refreshToken, appId);

                            //var menuRequest = new MenuRequest()
                            //{
                            //    UserToken = refreshToken,
                            //    ApplicationID = appId
                            //};

                            //var userMenuRaw = await accessClient.GetNewMenuByTokenAndApplicationIDAsync(menuRequest);
                            //var userMenu = userMenuRaw.MenuReplies.ToList();

                            bool isValidMenu = false;

                            if (userMenu != null && userMenu.Any())
                            {
                                // Cek item pertama
                                var firstItem = userMenu.First();

                                if (!string.IsNullOrEmpty(firstItem.ErrorMessage))
                                {
                                    _logger.LogError($"[SharedAuth] API Menu mengembalikan Error: {firstItem.ErrorMessage}");
                                    isValidMenu = false;
                                }
                                else
                                {
                                    isValidMenu = true;
                                }
                            }

                            if (isValidMenu)
                            {
                                _logger.LogInformation($"[SharedAuth] Menu Valid ({userMenu.Count()} items). Saving to Redis.");
                                await redisService.SetAsync(redisKeyMenu, userMenu, TimeSpan.FromHours(8));
                            }
                            else
                            {
                                _logger.LogWarning($"[SharedAuth] Menu TIDAK disimpan ke Redis karena Invalid/Error.");
                            }

                            // B. Load Company (Butuh UserID)
                            var userCompany = await companyService.GetUserCompanyGroup(userId);

                            // C. Load Profile (Butuh UserID)
                            var userProfile = await userProfileService.GetUserProfileByUsernameAsync(userId);

                            // Simpan ke Redis (Cache 8 Jam)
                            // Controller/Filter akan membaca key yang sama persis
                            if (userMenu != null)
                                await redisService.SetAsync(redisKeyMenu, userMenu, TimeSpan.FromHours(8));

                            if (userCompany != null)
                                await redisService.SetAsync(redisKeyCompany, userCompany, TimeSpan.FromHours(8));

                            if (userProfile != null)
                            {
                                await redisService.SetAsync(redisKeyProfile, userProfile, TimeSpan.FromHours(8));
                                context.Items["Shared_UserProfile"] = userProfile;
                            }

                            // _logger.LogInformation($"[SharedAuth] Hydration Success for User: {userId} AppID: {appId}");
                        }
                        catch (Exception ex)
                        {
                            // Jangan throw error, log saja. Agar user tetap bisa masuk halaman (walau data kosong)
                            // Atau redirect unauthorized jika datanya kritikal.
                            _logger.LogError(ex, "[SharedAuth] Hydration Error.");

                            // Opsional: Jika data menu gagal load, anggap unauthorized
                            // await HandleUnauthorized(context);
                            // return;
                        }
                    }
                }
            }

            // Lanjut ke Action Filter / Controller
            await _next(context);
        }

        private async Task HandleUnauthorized(HttpContext context)
        {
            CookieHelper.DetachAccessTokenCookie(context);
            string loginUrl = _config["Auth:LoginRedirect"];

            // _logger.LogInformation($"[SharedAuth] Unauthorized. Redirecting...");

            if (!string.IsNullOrEmpty(loginUrl))
                context.Response.Redirect(loginUrl);
            else
                context.Response.StatusCode = 401;
        }
    }
}