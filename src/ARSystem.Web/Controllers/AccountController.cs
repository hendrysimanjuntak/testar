using ARSystem.Application.DTOs.Master;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.Master;
using ARSystem.Application.Security;
using ARSystem.Integration.SecureAccess.Helpers;
using ARSystem.Integration.SecureAccess.Models.Account;
using ARSystem.Integration.SecureAccess.Services.User;
using ARSystem.Web.Helper;
using ARSystem.Web.Models;
using ARSystem.Web.Models.UserCompany;
//using ARSystem.Web.Services.CompanyGroupService;
using ARSystem.Web.ViewModels;
using Azure;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SecureAccessService;
using SecureAccessServiceReference;
using System;
using System.Runtime.ConstrainedExecution;
using System.Security.Claims;
using System.Text.Json;
using static SecureAccessService.Authentication;

namespace ARSystem.Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IAccountService _accountService;
        private readonly IAccessService _accessService;
        private readonly IUserProfileService _userProfileService;
        private readonly IUserCompanyGroupService _companyGroupService;
        private readonly Authentication.AuthenticationClient _authClient;
        private readonly IConfiguration _configuration;

        // Kunci untuk menyimpan state sementara di TempData
        private const string PendingMfaUserIdKey = "PendingMfaUserId";
        private const string PendingMfaUserNameKey = "PendingMfaUserName";
        private const string PendingMfaUserKey = "PendingMfaAuthKey"; // Opsional: simpan seluruh user data
        private const string PendingSessionTokenKey = "PendingSessionToken";

        private readonly IRecaptchaService _recaptchaService; // Inject reCAPTCHA service
                                                              //private readonly RecaptchaSettings _recaptchaSettings; // Inject settings untuk dapat SiteKey
        private readonly IOptions<RecaptchaSettings> _recaptchaOptions;
        private readonly IOptions<ApplicationInfoSettings> _applicationInfoOption;
        private readonly IRedisCacheService _redisCacheService;

        public AccountController(
            ILogger<AccountController> logger,
            IAccountService accountService,
            IAccessService accessService,
            IUserProfileService userProfileService,
            IUserCompanyGroupService companyGroupService,
            IRecaptchaService recaptchaService,
            IOptions<RecaptchaSettings> recaptchaOptions,
            IOptions<ApplicationInfoSettings> applicationInfoOption,
            IRedisCacheService redisCacheService,
            Authentication.AuthenticationClient authClient,
            IConfiguration configuration
            )
        {
            _logger = logger;
            _accountService = accountService;
            _accessService = accessService;
            _userProfileService = userProfileService;
            _companyGroupService = companyGroupService;
            _recaptchaService = recaptchaService;
            _recaptchaOptions = recaptchaOptions;
            _applicationInfoOption = applicationInfoOption;
            _redisCacheService = redisCacheService;
            _authClient = authClient;
            _configuration = configuration;
        }

        private void SetRecaptchaViewData()
        {
            var settings = _recaptchaOptions.Value; // Ambil settings dari IOptions
            ViewData["RecaptchaActiveVersion"] = settings.ActiveVersion?.ToLowerInvariant();
            ViewData["RecaptchaSiteKey"] = settings.GetActiveSiteKey();
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null, bool expired = false)
        {
            // Kalau user sudah login dan tidak sedang mengakses halaman redirect balik
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            // Handle pesan expired
            if (expired)
            {
                TempData["Expired"] = true;
            }

            ViewData["ReturnUrl"] = returnUrl;
            SetRecaptchaViewData();
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            SetRecaptchaViewData(); // Panggil helper jika harus return view
            returnUrl = returnUrl ?? Url.Content("~/");

            // 1. Verifikasi reCAPTCHA (panggilan ke service sama, service yg handle versi)
            if (!await _recaptchaService.VerifyAsync(model.RecaptchaToken, "login"))
            {
                ModelState.AddModelError(nameof(model.RecaptchaToken), "Verifikasi reCAPTCHA gagal.");
                return View(model);
            }

            // 2. Validasi Kredensial via WCF
            if (ModelState.IsValid)
            {
                var user = await _accountService.LoginValidationAsync(model.UserId, model.Password);

                if (user.IsPasswordDefault)
                {
                    _logger.LogWarning("Password Default");
                    ModelState.AddModelError(string.Empty, "Password Default");
                    return View(model);
                }
                else if (user.IsPasswordExpired)
                {
                    _logger.LogWarning("Password Expired");
                    ModelState.AddModelError(string.Empty, "Password Expired");
                    return View(model);
                }
                else if (user.ErrorMessage != "")
                {
                    _logger.LogWarning($"Invalid credentials for User ID: {model.UserId}.#{user.ErrorMessage}");
                    ModelState.AddModelError(string.Empty, $"Login failed. {user.ErrorMessage}");
                    return View(model);
                }
                else if (user.ErrorMessage == "") // Kredensial Valid
                {
                    user = await _accountService.LoginAsync(model.UserId, model.Password);

                    _logger.LogInformation($"Credentials valid for User ID: {model.UserId}. Checking MFA status.");

                    // 3. Cek apakah MFA App aktif untuk user ini
                    bool isMfaAppEnabled = await _accountService.IsMfaAppEnabledAsync();

                    if (isMfaAppEnabled)
                    {
                        _logger.LogInformation($"MFA App is enabled for User ID: {model.UserId}. Redirecting to MFA page.");

                        // 4. Ambil detail MFA (termasuk AuthKey) untuk disimpan sementara
                        mstUserMFA? mfaDetails = await _accountService.GetMfaDetailsAsync(model.UserId); // Ganti MfaDetailsData
                        if (mfaDetails == null || string.IsNullOrEmpty(mfaDetails.AuthenticatorKey)) // Ganti nama properti
                        {
                            _logger.LogError($"Failed to retrieve MFA details or AuthenticatorKey for User ID: {model.UserId} even though MFA app is enabled.");
                            ModelState.AddModelError(string.Empty, "Gagal memproses status MFA Anda. Silakan coba lagi atau hubungi administrator.");
                            return View(model);
                        }

                        // Simpan UserId, Password dan AuthKey ke TempData
                        SetTempData(mfaDetails.UserID, user.UserFullName, mfaDetails.AuthenticatorKey, user.UserToken.ToString());
                        KeepTempData();

                        return RedirectToAction(nameof(Mfa), new { ReturnUrl = returnUrl });
                    }
                    else // MFA App tidak aktif, langsung login
                    {
                        _logger.LogInformation($"MFA App is NOT enabled for User ID: {model.UserId}. Proceeding to sign in.");

                        // 5. Ambil detail user untuk klaim
                        vmUserLogin? userDetails = await _accountService.LoginAsync(model.UserId, model.Password);
                        if (userDetails == null)
                        {
                            _logger.LogError($"Failed to retrieve user details for User ID: {model.UserId} after successful login validation.");
                            ModelState.AddModelError(string.Empty, "Gagal mengambil detail user. Silakan coba lagi.");
                            return View(model);
                        }
                        // 6. Sign In User
                        await SignInUserAsync(userDetails);
                        return RedirectToLocal(returnUrl);
                    }
                }
                else // Kredensial Tidak Valid
                {
                    _logger.LogWarning($"Invalid credentials for User ID: {model.UserId}.#{user.ErrorMessage}");
                    ModelState.AddModelError(string.Empty, "Login gagal. User ID atau Password salah.");
                    return View(model);
                }
            }
            return View(model); // Jika ModelState awal tidak valid (selain reCaptcha)

        }

        // GET: /Account/Mfa (Logika Baru)
        [HttpGet]
        public async Task<IActionResult> Mfa(string? returnUrl = null)
        {
            // 1. Ambil state dari TempData
            var pendingUserName = TempData[PendingMfaUserNameKey] as string;
            var pendingUserId = TempData[PendingMfaUserIdKey] as string;
            var pendingAuthKey = TempData[PendingMfaUserKey] as string;
            var pendingSessionToken = ((Guid)TempData[PendingSessionTokenKey]).ToString();

            if (IsNullTempData())
            {
                _logger.LogWarning("MFA GET page accessed without pending MFA state (UserId or AuthKey missing).");
                return RedirectToAction(nameof(Login));
            }


            // Optional tapi bagus: Validasi token sesi di sini sebelum menampilkan halaman MFA
            var validationResult = await _accountService.ValidateTokenAsync(pendingSessionToken);
            if (validationResult == null)
            {
                _logger.LogWarning($"MFA GET: Session token '{pendingSessionToken}' is no longer valid according to WCF. Redirecting to login.");
                RemoveTempData();
                return RedirectToAction(nameof(Login));
            }

            // 2. Ambil detail MFA terbaru dari WCF
            mstUserMFA? mfaDetails = await _accountService.GetMfaDetailsAsync(pendingUserId);
            if (mfaDetails == null)
            {
                _logger.LogError($"Failed to retrieve MFA details for pending User ID: {pendingUserId} on MFA GET page.");
                // Tampilkan error atau redirect ke login? Redirect lebih aman.
                RemoveTempData();
                // Set TempData error message?
                return RedirectToAction(nameof(Login));
            }

            var viewModel = new MfaViewModel
            {
                ReturnUrl = returnUrl,
                IsMfaEnabledByUser = mfaDetails.IsTwoFactorEnabled
            };

            // 3. Jika MFA belum diaktifkan user (setup baru), ambil QR Code
            if (!viewModel.IsMfaEnabledByUser)
            {
                _logger.LogInformation($"MFA is not yet enabled by user {pendingUserId}. Getting QR code.");
                viewModel.QrCodeBase64 = await _accountService.GetMfaQrCodeAsync(pendingAuthKey, pendingUserId);
                if (string.IsNullOrEmpty(viewModel.QrCodeBase64))
                {
                    _logger.LogError($"Failed to retrieve QR Code for pending User ID: {pendingUserId}.");
                    // Tampilkan pesan error di halaman MFA?
                    ModelState.AddModelError(string.Empty, "Gagal memuat QR Code untuk setup MFA.");
                    // Tetap tampilkan view MFA tanpa QR?
                }
            }

            // 4. Kirim SiteKey Recaptcha dan siapkan state untuk POST
            KeepTempData();

            return View(viewModel);
        }

        // POST: /Account/Mfa (Logika Baru)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Mfa(MfaViewModel model)
        {
            var returnUrl = model.ReturnUrl ?? Url.Content("~/");

            var pendingUserId = TempData[PendingMfaUserIdKey] as string;
            var pendingUserName = TempData[PendingMfaUserNameKey] as string;
            var pendingAuthKey = TempData[PendingMfaUserKey] as string;
            var pendingSessionToken = ((Guid)TempData[PendingSessionTokenKey]).ToString();

            // 1. Check state dari TempData
            if (IsNullTempData())
            {
                _logger.LogError("MFA POST failed: Pending MFA state (UserId or AuthKey) not found in TempData.");
                ModelState.AddModelError(string.Empty, "Sesi verifikasi MFA tidak valid atau sudah berakhir.");
                return View(model); // Tampilkan error di view MFA
            }

            // 2. Panggil WCF Verify MFA via AuthService
            if (ModelState.IsValid)
            {
                // 3. VALIDASI TOKEN SESI (SessionToken) via WCF
                vmUserCredential validatedUserData = await _accountService.ValidateTokenAsync(pendingSessionToken); // Ganti LoginResponseData

                if (validatedUserData != null) // Token Sesi Valid
                {
                    // Sanity check UserID
                    if (validatedUserData.UserID != pendingUserId) { /* ... error mismatch UserID ... */ return View(model); }

                    _logger.LogInformation($"SessionToken validated for User ID: {pendingUserId}. Verifying TOTP code.");


                    bool isMfaValid = await _accountService.VerifyMfaAsync(model.TwoFactorCode, pendingUserId, pendingAuthKey);

                    if (isMfaValid)
                    {
                        _logger.LogInformation($"MFA code verified successfully for User ID: {pendingUserId}. Proceeding to sign in.");

                        // 4. Ambil detail user untuk klaim
                        mstUserMFA? userDetails = await _accountService.GetMfaDetailsAsync(pendingUserId); // Ganti UserProfileData
                        if (userDetails == null)
                        {
                            _logger.LogError($"Failed to retrieve user details for User ID: {pendingUserId} after successful MFA verification.");
                            ModelState.AddModelError(string.Empty, "Gagal mengambil detail user setelah verifikasi MFA.");
                            KeepTempData();
                            return View(model);
                        }

                        // 5. Sign In User
                        await SignInUserAsync(new vmUserLogin()
                        {
                            UserID = pendingUserId,
                            UserToken = pendingSessionToken,
                            UserFullName = pendingUserName
                        }); // Kirim UserProfileData

                        // 6. Hapus state TempData
                        RemoveTempData();

                        return RedirectToLocal(returnUrl);
                    }
                    else // Kode MFA Tidak Valid
                    {
                        _logger.LogWarning($"Invalid MFA code entered for User ID: {pendingUserId}.");
                        ModelState.AddModelError(string.Empty, "Kode autentikator tidak valid.");
                        // Jaga state TempData agar user bisa coba lagi
                        KeepTempData();
                        // Kita perlu set ulang properti IsMfaEnabledByUser dan QrCodeBase64 jika kembali ke view
                        // Panggil lagi GetMfaDetails dan GetQrCode jika perlu, atau tampilkan pesan saja
                        // Untuk simple:
                        model.IsMfaEnabledByUser = true; // Asumsi jika sudah input kode, pasti sudah lewati QR
                        model.QrCodeBase64 = null;
                        return View(model);
                    }
                }
            }

            // Jika ModelState awal tidak valid (bukan reCaptcha)
            KeepTempData();
            // Perlu set ulang IsMfaEnabledByUser / QrCodeBase64
            var details = await _accountService.GetMfaDetailsAsync(pendingUserId); // Ambil ulang status
            if (details != null)
            {
                model.IsMfaEnabledByUser = details.IsTwoFactorEnabled; // Ganti nama properti
                if (!model.IsMfaEnabledByUser)
                {
                    model.QrCodeBase64 = await _accountService.GetMfaQrCodeAsync(pendingAuthKey, pendingUserId);
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            _logger.LogInformation($"[LOGOUT DEBUG] Request HTTPS: {Request.IsHttps}");
            _logger.LogInformation($"[LOGOUT DEBUG] User Name: {User.Identity?.Name}");
            _logger.LogInformation($"[LOGOUT DEBUG] Auth Type: {User.Identity?.AuthenticationType}");

            var authMode = _configuration["Auth:Mode"];
            bool isJwtMode = string.Equals(authMode, "JWT", StringComparison.OrdinalIgnoreCase);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst("nameid")?.Value;

            var appId = _configuration["ApplicationInfo:ApplicationID"] ?? "0";

            if (!string.IsNullOrEmpty(userId))
            {
                try
                {
                    await _redisCacheService.RemoveAsync($"UserMenu:{appId}:{userId}");
                    await _redisCacheService.RemoveAsync($"UserProfile:{appId}:{userId}");
                    await _redisCacheService.RemoveAsync($"UserCompany:{appId}:{userId}");
                }
                catch (Exception ex)
                {
                }
            }

            if (isJwtMode)
            {
                // === MODE JWT ===
                var accessTokenCookieName = ConfigHelper.GetAccessTokenCookieName();
                var accessToken = CookieHelper.GetCookieByName(HttpContext, accessTokenCookieName);

                // 1. Request Logout ke Server (Fire and Forget / Safe Call)
                if (!string.IsNullOrEmpty(accessToken))
                {
                    try
                    {
                        var logoutRequest = new SSOLogoutRequest { Token = accessToken };

                        // Gunakan Async agar performa lebih baik
                        await _authClient.SSOLogoutAsync(logoutRequest);
                    }
                    catch (Exception ex)
                    {
                        // PENTING: Jika server error (misal down), biarkan code lanjut ke bawah.
                        // Jangan sampai user gagal logout di browser cuma karena server timeout.
                        _logger.LogError(ex, "Gagal call SSOLogout ke server, tapi lanjut clear cookie lokal.");
                    }
                }

                // 2. Hapus Cookie di Client (Wajib)
                CookieHelper.DetachAccessTokenCookie(HttpContext);
                CookieHelper.DetachRefreshTokenCookie(HttpContext);

                // 3. Redirect ke Halaman Login Portal
                string portalLoginUrl = _configuration["Auth:LoginRedirect"];
                return Redirect(portalLoginUrl);
            }
            else
            {
                // === MODE TRADITIONAL ===
                var userToken = User.FindFirst(CustomClaimTypes.UserToken)?.Value;
                if (!string.IsNullOrEmpty(userToken))
                {
                    await _accountService.LogoutAsync(userToken);
                    var redisKey = $"UserMenu:{userToken}";
                    await _redisCacheService.RemoveAsync(redisKey);
                }
                if (!string.IsNullOrEmpty(userToken))
                {
                    string redisKey = $"UserCompany:{userToken}";
                    await _redisCacheService.RemoveAsync(redisKey);
                }

                await HttpContext.SignOutAsync();
                Response.Cookies.Delete("CompanyGroupID");

                RemoveTempData();
                _logger.LogInformation("User logged out.");
                return RedirectToAction("Index", "Home");
            }
        }



        // --- Helper Methods ---

        // Update parameter helper SignInUserAsync
        private async Task SignInUserAsync(vmUserLogin user)
        {
            var profile = await _userProfileService.GetUserProfileByUsernameAsync(user.UserID);

            var claims = new List<Claim>
            {
                new Claim(CustomClaimTypes.UserId, profile.Username),
                new Claim(CustomClaimTypes.EmployeeID, profile.EmployeeID),
                new Claim(CustomClaimTypes.FullName, profile.Name),
                new Claim(CustomClaimTypes.Email, profile.Email),
                new Claim(CustomClaimTypes.Phone, profile.Phone),
                new Claim(CustomClaimTypes.ProfilePictureUrl, profile.Avatar),
                new Claim(CustomClaimTypes.PositionCode, profile.PositionCode),
                new Claim(CustomClaimTypes.PositionName, profile.PositionName),
                new Claim(CustomClaimTypes.JobTitleCode, profile.JobTitleCode),
                new Claim(CustomClaimTypes.JobTitleName, profile.JobTitleName),
                new Claim(CustomClaimTypes.Superior, profile.Superior),
                new Claim(CustomClaimTypes.DepartmentCode, profile.DepartmentCode),
                new Claim(CustomClaimTypes.DepartmentName, profile.DepartmentName),
                new Claim(CustomClaimTypes.DivisionCode, profile.DivisionCode),
                new Claim(CustomClaimTypes.DivisionName, profile.DivisionName),
                new Claim(CustomClaimTypes.DirectorateCode, profile.DirectorateCode),
                new Claim(CustomClaimTypes.DirectorateName, profile.DirectorateName),
                new Claim(CustomClaimTypes.Avatar, profile.Avatar),
                new Claim(CustomClaimTypes.UserToken, user.UserToken)

            };



            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = false };

            Response.Cookies.Delete("CompanyGroupID");

            await GetOrSetUserMenuAsync(user.UserToken);

            var principal = new ClaimsPrincipal(claimsIdentity);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);


            await GetOrSetCompanyGroupAsync(user.UserID, user.UserToken);
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                // Redirect ke halaman default jika returnUrl tidak valid atau berbahaya
                return RedirectToAction("Index", "Home"); // Ganti sesuai struktur Anda
            }
        }

        private void KeepTempData()
        {
            TempData.Keep(PendingMfaUserIdKey);
            TempData.Keep(PendingMfaUserNameKey);
            TempData.Keep(PendingMfaUserKey);
            TempData.Keep(PendingSessionTokenKey);
        }

        private void RemoveTempData()
        {
            TempData.Remove(PendingMfaUserIdKey);
            TempData.Remove(PendingMfaUserNameKey);
            TempData.Remove(PendingMfaUserKey);
            TempData.Remove(PendingSessionTokenKey);
        }

        private void SetTempData(string _pendingMfaUserIdKey, string _pendingMfaUserNameKey, string _pendingMfaUserKey, string _pendingSessionTokenKey)
        {

            TempData[PendingMfaUserIdKey] = _pendingMfaUserIdKey;
            TempData[PendingMfaUserNameKey] = _pendingMfaUserNameKey;
            TempData[PendingMfaUserKey] = _pendingMfaUserKey;
            TempData[PendingSessionTokenKey] = _pendingSessionTokenKey;
        }

        private bool IsNullTempData()
        {
            var pendingUserId = TempData[PendingMfaUserIdKey] as string;
            var pendingUserName = TempData[PendingMfaUserNameKey] as string;
            var pendingAuthKey = TempData[PendingMfaUserKey] as string;
            var pendingSessionToken = ((Guid)TempData[PendingSessionTokenKey]).ToString();

            if (string.IsNullOrEmpty(pendingUserId) || string.IsNullOrEmpty(pendingUserName) || string.IsNullOrEmpty(pendingSessionToken) || string.IsNullOrEmpty(pendingAuthKey))
            {
                return true;
            }

            return false;
        }
        private async Task<vwUserMenuNew[]> GetOrSetUserMenuAsync(string userToken)
        {
            if (string.IsNullOrEmpty(userToken))
                return Array.Empty<vwUserMenuNew>();

            string redisKey = $"UserMenu:{userToken}";

            var cachedMenu = await _redisCacheService.GetAsync<vwUserMenuNew[]>(redisKey);
            if (cachedMenu != null)
                return cachedMenu;

            var userMenu = await _accessService.GetMenuToListFilteredByUserNewAsync(userToken, int.Parse(_applicationInfoOption.Value.ApplicationID));
            await _redisCacheService.SetAsync(redisKey, userMenu, TimeSpan.FromHours(8));

            return userMenu;
        }
        private async Task<List<UserCompanyDto>> GetOrSetCompanyGroupAsync(string UserID, string userToken)
        {
            if (string.IsNullOrEmpty(userToken))
                return new List<UserCompanyDto>();

            string redisKey = $"UserCompany:{userToken.Trim()}";

            var cachedCompany = await _redisCacheService.GetAsync<List<UserCompanyDto>>(redisKey);

            if (cachedCompany != null)
                return cachedCompany;

            List<UserCompanyDto> userCompany = await _companyGroupService.GetUserCompanyGroup(UserID).ConfigureAwait(false);
            await _redisCacheService.SetAsync(redisKey, userCompany, TimeSpan.FromHours(8));

            return userCompany;
        }
    }
}
