using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Security;
using ARSystem.Domain.Models;
using ARSystem.Integration.SecureAccess.Models.Account;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services
{
    public class ApplicationContext : IApplicationContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserAccessValidationService _userService; // Untuk memvalidasi hak akses tenant


        //Handle For Task Run (Not Thread Safe)
        private CurrentUser? _manualUser;
        private int? _manualCompanyGroupId;
        private int? _manualCompanyId;
        private string? _manualCompanyGroupName;

        public ApplicationContext(IHttpContextAccessor httpContextAccessor, IUserAccessValidationService userService)
        {
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
        }

        public CurrentUser User
        {
            get
            {
                var context = _httpContextAccessor.HttpContext;
                if (context == null) return null;

                if (context.Items.TryGetValue("Shared_UserProfile", out var profileObj) && profileObj is UserProfile profile)
                {
                    // Map dari UserProfile (Full Data) ke CurrentUser
                    return new CurrentUser
                    {
                        UserId = profile.UserID, // Atau profile.EmployeeID tergantung mapping Anda
                        UserName = profile.Name,
                        EmployeeID = profile.EmployeeID, // Data Lengkap tersedia disini!
                        Email = profile.Email,
                        Phone = profile.Phone,
                        ProfilePictureUrl = profile.Avatar,

                        // Property Jabatan Lengkap
                        PositionCode = profile.PositionCode,
                        PositionName = profile.PositionName,
                        JobTitleCode = profile.JobTitleCode, // Sesuaikan nama property
                        Superior = profile.Superior,     // Sesuaikan nama property

                        // Property Organisasi Lengkap
                        DepartmentCode = profile.DepartmentCode,
                        DepartmentName = profile.DepartmentName,
                        DivisionCode = profile.DivisionCode,
                        DivisionName = profile.DivisionName,
                        DirectorateCode = profile.DirectorateCode,
                        DirectorateName = profile.DirectorateName,

                        Avatar = profile.Avatar,
                        UserToken = GetUserToken(context) // Helper di bawah
                    };
                }

                var userClaims = context.User;
                if (userClaims?.Identity?.IsAuthenticated == true)
                {
                    return new CurrentUser
                    {
                        UserId = userClaims.FindFirst(CustomClaimTypes.UserId)?.Value,
                        UserName = userClaims.FindFirst(CustomClaimTypes.FullName)?.Value,
                        EmployeeID = userClaims.FindFirst(CustomClaimTypes.EmployeeID)?.Value,
                        Email = userClaims.FindFirst(CustomClaimTypes.Email)?.Value,
                        Phone = userClaims.FindFirst(CustomClaimTypes.Phone)?.Value,
                        ProfilePictureUrl = userClaims.FindFirst(CustomClaimTypes.ProfilePictureUrl)?.Value,
                        PositionCode = userClaims.FindFirst(CustomClaimTypes.PositionCode)?.Value,
                        PositionName = userClaims.FindFirst(CustomClaimTypes.PositionName)?.Value,
                        JobTitleCode = userClaims.FindFirst(CustomClaimTypes.JobTitleName)?.Value,
                        Superior = userClaims.FindFirst(CustomClaimTypes.Superior)?.Value,
                        DepartmentCode = userClaims.FindFirst(CustomClaimTypes.DepartmentCode)?.Value,
                        DepartmentName = userClaims.FindFirst(CustomClaimTypes.DepartmentName)?.Value,
                        DivisionCode = userClaims.FindFirst(CustomClaimTypes.DivisionCode)?.Value,
                        DivisionName = userClaims.FindFirst(CustomClaimTypes.DivisionName)?.Value,
                        DirectorateCode = userClaims.FindFirst(CustomClaimTypes.DirectorateCode)?.Value,
                        DirectorateName = userClaims.FindFirst(CustomClaimTypes.DirectorateName)?.Value,
                        Avatar = userClaims.FindFirst(CustomClaimTypes.Avatar)?.Value,
                        UserToken = userClaims.FindFirst(CustomClaimTypes.UserToken)?.Value
                    };
                }
                return null;
            }
        }

        public int? CompanyGroupID
        {
            get
            {
                if (_manualCompanyGroupId.HasValue) return _manualCompanyGroupId.Value;

                // BACA LANGSUNG DARI COOKIE
                if (_httpContextAccessor.HttpContext?.Request.Cookies.TryGetValue("CompanyGroupID", out var cookieValue) == true &&
                    int.TryParse(DecodeBTOA(cookieValue), out int groupId))
                {
                    return groupId;
                }
                return null;
            }
        }

        public int? CompanyID
        {
            get
            {
                if (_manualCompanyId.HasValue) return _manualCompanyId.Value;

                // BACA LANGSUNG DARI COOKIE
                if (_httpContextAccessor.HttpContext?.Request.Cookies.TryGetValue("CompanyID", out var cookieValue) == true &&
                    int.TryParse(cookieValue, out int companyId))
                {
                    return companyId;
                }
                return null;
            }
        }
        public string? CompanyGroupName
        {
            get
            {
                if (!string.IsNullOrEmpty(_manualCompanyGroupName)) return _manualCompanyGroupName;

                // BACA LANGSUNG DARI COOKIE
                if (_httpContextAccessor.HttpContext?.Request.Cookies.TryGetValue("CompanyGroupName", out var companyGroupName) == true)
                {
                    return DecodeBTOA(companyGroupName);
                }
                return null;
            }
        }
        public async Task<bool> IsUserAuthorizedForTenant(int companyGroupId, int? companyId)
        {
            if (User == null) return false;
            return await _userService.IsUserAuthorizedForTenant(User.UserId, companyGroupId, companyId);
        }

        public void SetRunContext(CurrentUser user, int? companyGroupId, int? companyId, string? companyGroupName)
        {
            _manualUser = user;
            _manualCompanyGroupId = companyGroupId;
            _manualCompanyId = companyId;
            _manualCompanyGroupName = companyGroupName;
        }

        private string EncodeBTOA(string toEncode)
        {
            byte[] bytes = Encoding.GetEncoding(28591).GetBytes(toEncode);
            string toReturn = Convert.ToBase64String(bytes);
            return toReturn;
        }
        private string DecodeBTOA(string toDecode)
        {
            int mod4 = toDecode.Length % 4;
            if (mod4 > 0)
            {
                toDecode += new string('=', 4 - mod4);
            }
            string toReturn = Encoding.UTF8.GetString(Convert.FromBase64String(toDecode));
            return toReturn;
        }

        private string GetUserToken(HttpContext context)
        {
            // Prioritas Cookie
            if (context.Request.Cookies.TryGetValue("Access-Token", out string cookieToken))
                return cookieToken;

            // Fallback Claims
            return context.User.FindFirst(CustomClaimTypes.UserToken)?.Value;
        }
    }
}
