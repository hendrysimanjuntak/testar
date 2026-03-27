using ARSystem.Application.DTOs.Master;
using ARSystem.Application.Interfaces;
using ARSystem.Integration.SecureAccess.Interfaces;
using ARSystem.Integration.SecureAccess.Models.Account;
using SecureAccessServiceReference;
using System.Security.Claims;

namespace ARSystem.Web.Services
{
    public class LayoutRescueService : ILayoutRescueService
    {
        private readonly IRedisCacheService _redisService;
        private readonly IConfiguration _config;

        public LayoutRescueService(IRedisCacheService redisService, IConfiguration config)
        {
            _redisService = redisService;
            _config = config;
        }

        public async Task<Dictionary<string, object>> GetLayoutDataAsync(ClaimsPrincipal user)
        {
            var result = new Dictionary<string, object>();

            try
            {
                string userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                ?? user.FindFirst("nameid")?.Value;

                string appId = _config["ApplicationInfo:ApplicationID"] ?? "0";

                if (string.IsNullOrEmpty(userId)) return result;

                // 1. Load Profile
                string keyProfile = $"UserProfile:{appId}:{userId}";
                var profile = await _redisService.GetAsync<UserProfile>(keyProfile);
                if (profile != null)
                {
                    result["UserFullName"] = profile.Name;
                    result["UserAvatar"] = profile.Avatar;
                    result["UserPosition"] = profile.PositionName;
                }

                // 2. Load Menu
                string keyMenu = $"UserMenu:{appId}:{userId}";
                var menu = await _redisService.GetAsync<vwUserMenuNew[]>(keyMenu);
                if (menu != null)
                {
                    result["UserMenu"] = menu.ToList();
                }

                // 3. Load Company
                string keyCompany = $"UserCompany:{appId}:{userId}";
                var companies = await _redisService.GetAsync<List<UserCompanyDto>>(keyCompany);
                if (companies != null)
                {
                    result["AllCompanies"] = companies;
                    result["SelectedCompany"] = companies.FirstOrDefault();
                }
            }
            catch
            {
            }

            return result;
        }
    }
}
