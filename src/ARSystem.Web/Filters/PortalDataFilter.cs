using ARSystem.Application.DTOs.Master;
using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Integration.SecureAccess.Helpers;
using ARSystem.Integration.SecureAccess.Models.Account;
using ARSystem.Web.Helper;
using ARSystem.Web.Models.UserCompany;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SecureAccessServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ARSystem.Web.Filters
{
    public class PortalDataFilter : IAsyncActionFilter
    {
        private readonly IRedisCacheService _redisCacheService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PortalDataFilter> _logger;

        public PortalDataFilter(IRedisCacheService redisCacheService, IConfiguration configuration, ILogger<PortalDataFilter> logger)
        {
            _redisCacheService = redisCacheService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (context.Controller is Controller controller)
            {
                string userId = GetCurrentUserId(context.HttpContext);
                string appId = _configuration["ApplicationInfo:ApplicationID"] ?? "0";

                if (!string.IsNullOrEmpty(userId))
                {
                    var t1 = LoadUserMenuAsync(controller, userId, appId);
                    var t2 = LoadUserCompaniesAsync(context.HttpContext, controller, userId, appId);
                    var t3 = LoadUserProfileAsync(controller, userId, appId);

                    await Task.WhenAll(t1, t2, t3);
                }
                else
                {
                    controller.ViewData["UserMenu"] = new List<vwUserMenuNew>();
                    controller.ViewData["AllCompanies"] = new List<UserCompanyDto>();
                }

                controller.ViewBag.IsProduction = ConfigHelper.IsProduction();
            }

            await next();
        }

        private string GetCurrentUserId(HttpContext context)
        {
            return context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? context.User.FindFirst("nameid")?.Value
                   ?? "";
        }

        private async Task LoadUserMenuAsync(Controller controller, string userId, string appId)
        {
            string redisKey = $"UserMenu:{appId}:{userId}";

            try
            {
                var cachedMenu = await _redisCacheService.GetAsync<vwUserMenuNew[]>(redisKey);

                if (cachedMenu != null)
                    controller.ViewData["UserMenu"] = cachedMenu.ToList();
                else
                    controller.ViewData["UserMenu"] = new List<vwUserMenuNew>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading Menu from Redis Key: {redisKey}");
                controller.ViewData["UserMenu"] = new List<vwUserMenuNew>();
            }
        }

        private async Task LoadUserCompaniesAsync(HttpContext context, Controller controller, string userId, string appId)
        {
            string redisKey = $"UserCompany:{appId}:{userId}";

            try
            {
                var companies = await _redisCacheService.GetAsync<List<UserCompanyDto>>(redisKey);

                if (companies == null || companies.Count == 0)
                {
                    controller.ViewData["AllCompanies"] = new List<UserCompanyDto>();
                    controller.ViewData["SelectedCompany"] = null;
                    return;
                }

                var cookieCompanyId = context.Request.Cookies["CompanyGroupID"];

                if (!string.IsNullOrEmpty(cookieCompanyId))
                {
                    var selected = companies.FirstOrDefault(x => x.MstCompanyGroupID.ToString() == Common.DecodeBTOA(cookieCompanyId));

                    controller.ViewData["AllCompanies"] = companies;
                    controller.ViewData["SelectedCompany"] = selected ?? companies.First();
                }
                else
                {
                    var firstCompany = companies.First();
                    SetCompanyCookie(context, firstCompany.MstCompanyGroupID.ToString());

                    controller.ViewData["AllCompanies"] = companies;
                    controller.ViewData["SelectedCompany"] = firstCompany;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading Company from Redis Key: {redisKey}");
                controller.ViewData["AllCompanies"] = new List<UserCompanyDto>();
            }
        }

        private async Task LoadUserProfileAsync(Controller controller, string userId, string appId)
        {
            string redisKey = $"UserProfile:{appId}:{userId}";

            _logger.LogInformation($"[Filter DEBUG] Mencari Redis Key: '{redisKey}'");

            try
            {
                var userProfile = await _redisCacheService.GetAsync<UserProfile>(redisKey);

                if (userProfile != null)
                {
                    _logger.LogInformation($"[Filter DEBUG] Redis HIT! Data Ditemukan.");
                    _logger.LogInformation($"[Filter DEBUG] Isi Name: '{userProfile.Name}'");
                    _logger.LogInformation($"[Filter DEBUG] Isi Avatar: '{userProfile.Avatar}'");

                    controller.ViewBag.UserProfile = userProfile;
                    controller.ViewBag.UserFullName = userProfile.Name;
                    controller.ViewBag.UserAvatar = userProfile.Avatar;
                    controller.ViewBag.UserPosition = userProfile.PositionName;
                }
                else
                {
                    // [DEBUG LOG 3] Object NULL (Tidak ada di Redis)
                    _logger.LogWarning($"[Filter DEBUG] Redis MISS! Data Kosong/Null di Key: '{redisKey}'");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading Profile from Redis Key: {redisKey}");
            }
        }

        private void SetCompanyCookie(HttpContext context, string companyId)
        {
            var options = new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddHours(8),
                Path = "/",
                HttpOnly = true,
                Domain = null,
            };

            if (ConfigHelper.IsProduction())
            {
                options.Secure = true;
                options.SameSite = SameSiteMode.None;
            }
            else
            {
                options.Secure = false;
                options.SameSite = SameSiteMode.Lax;
            }

            context.Response.Cookies.Append("CompanyGroupID", Common.EncodeBTOA(companyId), options);
        }
    }
}