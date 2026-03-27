using ARSystem.Web.Helper;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using SecureAccessServiceReference;

namespace ARSystem.Web.Services.User
{
    public class AccountService : IAccountService
    {
        private readonly ILogger<AccountService> _logger;
        private readonly IUserService _loginClient;
        private readonly IMFAService _mfaClient;
        private readonly IConfiguration _configuration;
        private readonly int _applicationID;
        private readonly string _applicationName;
        public AccountService(ILogger<AccountService> logger, IUserService loginClient, IMFAService mfaClient, IConfiguration configuration)
        {
            _logger = logger;
            _loginClient = loginClient;
            _mfaClient = mfaClient;
            _configuration = configuration;

            var appInfo = _configuration.GetSection("ApplicationInfo");
            _applicationID = int.Parse(appInfo["ApplicationID"]!);
            _applicationName = appInfo["ApplicationName"]!;
        }


        public async Task<vmUserLogin> LoginValidationAsync(string userid, string password, HttpContext context)
        {
            try
            {
                var authRequest = new vmLogin
                {
                    UserID = userid,
                    Password = password,
                    IP = Common.GetClientIp(context),
                    Application = _applicationName,
                    ApplicationID = _applicationID,
                    UniqueTagID = Common.TBiGUniqueCode(context),
                    Browser = Common.GetBrowser(context),
                    UserAgent = Common.GetUserAgent(context),
                    IsImpersonation = false
                };

                var authResponse = await _loginClient.LoginValidationAsync(authRequest);

                return authResponse;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<vmUserLogin> LoginAsync(string userid, string password, HttpContext context)
        {
            try
            {
                var authRequest = new vmLogin
                {
                    UserID = userid,
                    Password = password,
                    IP = Common.GetClientIp(context),
                    Application = _applicationName,
                    ApplicationID = _applicationID,
                    UniqueTagID = Common.TBiGUniqueCode(context),
                    Browser = Common.GetBrowser(context),
                    UserAgent = Common.GetUserAgent(context),
                    IsImpersonation = false
                };

                var authResponse = await _loginClient.LoginAsync(authRequest);
                return authResponse;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<vmUserCredential?> ValidateTokenAsync(string sessionToken)
        {
            _logger.LogInformation($"Validating SessionToken via WCF.");
            if (string.IsNullOrEmpty(sessionToken)) return null;
            try
            {
                // Panggil WCF yang memvalidasi SessionToken & mengembalikan data user
                var wcfResult = await _loginClient.CheckUserTokenAsync(sessionToken);

                if (wcfResult.UserID != null)
                {
                    _logger.LogInformation($"SessionToken validated successfully. User ID: {wcfResult.UserID}");
                    if (string.IsNullOrEmpty(wcfResult.UserID) || !string.IsNullOrEmpty(wcfResult.ErrorMessage))
                    {
                        _logger.LogError($"WCF ValidateToken response is missing UserID or SessionToken.");
                        return null;
                    }
                    return wcfResult;
                }
                else
                {
                    _logger.LogWarning($"WCF SessionToken validation failed.");
                    return null;
                }
            }
            catch (Exception ex) { return null; }
        }


        public async Task LogoutAsync(string userToken)
        {
            _logger.LogInformation($"Attempting WCF logout with token.");
            if (string.IsNullOrEmpty(userToken))
            {
                _logger.LogWarning("WCF Logout skipped: Token is empty.");
                return; // Jangan panggil WCF jika token kosong
            }
            try
            {
                // Panggil method WCF Logout asli
                await _loginClient.LogoutAsync(userToken);
                _logger.LogInformation($"WCF logout call successful for token.");
            }
            catch (Exception ex)
            {
                // Log error tapi jangan throw, agar proses logout lokal tetap berjalan
                _logger.LogError(ex, $"Error calling WCF Logout service for token.");
            }
        }


        public async Task<bool> IsMfaAppEnabledAsync()
        {
            _logger.LogInformation($"Checking MFA app status via WCF for Application ID: {_applicationID}");
            try
            {
                return await _mfaClient.CheckMFAAppIsEnabledAsync(_applicationID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling WCF CheckMFAAppIsEnabled for Application ID: {_applicationID}");
                return false;
            }
        }

        public async Task<mstUserMFA?> GetMfaDetailsAsync(string userId)
        {
            _logger.LogInformation($"Getting MFA details via WCF for User ID: {userId}");
            try
            {
                return await _mfaClient.GetUserMFAAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling WCF GetUserMFA for User ID: {userId}");
                return null;
            }
        }

        public async Task<string?> GetMfaQrCodeAsync(string authenticatorKey, string userId)
        {
            _logger.LogInformation($"Getting MFA QR code via WCF for User ID: {userId}");
            try
            {
                return await _mfaClient.GetQRCodeAsync(authenticatorKey, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling WCF GetQRCode for User ID: {userId}");
                return null;
            }
        }

        public async Task<bool> VerifyMfaAsync(string totp, string userId, string authenticatorKey)
        {
            _logger.LogInformation($"Attempting WCF MFA verification for User ID: {userId}");
            try
            {
                // Panggil WCF MFA Service Anda
                bool isMfaValid = await _mfaClient.ValidateTOTPAsync(userId, authenticatorKey, totp, _applicationID);

                if (isMfaValid)
                {
                    _logger.LogInformation($"WCF MFA verification successful for User ID: {userId}");
                }
                else
                {
                    _logger.LogWarning($"WCF MFA verification failed for User ID: {userId}");
                }
                return isMfaValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling WCF MFA verification service for User ID: {userId}");
                return false;
            }
        }
    }
}
