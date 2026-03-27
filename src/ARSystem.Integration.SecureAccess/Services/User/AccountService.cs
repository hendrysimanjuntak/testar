using ARSystem.Integration.SecureAccess.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SecureAccessService;
using SecureAccessServiceReference;

namespace ARSystem.Integration.SecureAccess.Services.User
{
    public class AccountService : IAccountService
	{
		private readonly ILogger<AccountService> _logger;
		private readonly IUserService _loginClient;
		private readonly IMFAService _mfaClient;
		private readonly IConfiguration _configuration;
		private readonly int _applicationID;
		private readonly string _applicationName;
		private readonly IHttpContextAccessor _httpCtx;
		private readonly IBrowserTools _browserTools;
        private readonly Authentication.AuthenticationClient _authClient;

        public AccountService(ILogger<AccountService> logger, IUserService loginClient, IMFAService mfaClient, IConfiguration configuration, IBrowserTools browserTools,
            Authentication.AuthenticationClient authClient)
		{
			_logger = logger;
			_loginClient = loginClient;
			_mfaClient = mfaClient;
			_configuration = configuration;
			_browserTools = browserTools;

			var appInfo = _configuration.GetSection("ApplicationInfo");
			_applicationID = int.Parse(appInfo["ApplicationID"]!);
			_applicationName = appInfo["ApplicationName"]!;
            _authClient = authClient;
        }


		public async Task<vmUserLogin> LoginValidationAsync(string userid, string password)
		{
			try
			{
				var authRequest = new vmLogin
				{
					UserID = userid,
					Password = password,
					IP = _browserTools.GetClientIp(),
					Application = _applicationName,
					ApplicationID = _applicationID,
					UniqueTagID = _browserTools.TBiGUniqueCode(),
					Browser = _browserTools.GetBrowser(),
					UserAgent = _browserTools.GetUserAgent(),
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

		public async Task<vmUserLogin> LoginAsync(string userid, string password)
		{
			try
			{
				var authRequest = new vmLogin
				{
					UserID = userid,
					Password = password,
					IP = _browserTools.GetClientIp(),
					Application = _applicationName,
					ApplicationID = _applicationID,
					UniqueTagID = _browserTools.TBiGUniqueCode(),
					Browser = _browserTools.GetBrowser(),
					UserAgent = _browserTools.GetUserAgent(),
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

        public async Task<bool> CheckUserTokenAsync(string token)
        {
            // 1. Log Token yang dikirim (Cek apakah ada spasi/kutip aneh)
            _logger.LogInformation($"[AccountService] Sending CheckUserToken. Raw Token: '{token}'");

            var request = new UserTokenRequest
            {
                StrToken = token // Pastikan property ini sesuai dengan file .proto (biasanya strToken atau token)
            };

            try
            {
                // 2. Panggil gRPC
                //var response = await _authClient.CheckUserTokenAsync(request);
				var response = await _loginClient.CheckUserTokenAsync(token);
                // 3. Log Hasil Balikan Server SECARA DETAIL
                if (response == null)
                {
                    _logger.LogError("[AccountService] Response is NULL from gRPC Server.");
                    return false;
                }

                _logger.LogInformation($"[AccountService] Response Received. " +
                                       $"UserID: '{response.UserID}', " +
                                       //$"Response: '{response..ToString()}', " +
                                       $"UserRoleID: {response.UserRoleID}");

                // 4. Logic Penentuan Valid/Tidak
                // Sesuaikan dengan logic bisnis Anda. 
                // Biasanya token valid kalau UserID tidak kosong DAN user aktif.
                bool isValid = !string.IsNullOrEmpty(response.UserID);

                if (!isValid)
                {
                    _logger.LogWarning($"[AccountService] Token rejected because UserID is empty or null.");
                }

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[AccountService] RPC Error when calling CheckUserToken.");
                return false;
            }
        }
    }
}
