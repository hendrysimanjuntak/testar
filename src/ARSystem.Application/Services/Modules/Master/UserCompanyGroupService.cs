using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Application.Interfaces.Modules.Master;
using ARSystem.Application.DTOs.Master;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;
using ARSystem.Domain.Models;

namespace ARSystem.Application.Services.Modules.Master
{
    public class UserCompanyGroupService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IUserCompanyGroupService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<List<UserCompanyDto>> GetUserCompanyGroup(string userID)
        {
            var companyService = serviceProvider.GetRequiredService<ImstCompanyService>();
            var companyGroupService = serviceProvider.GetRequiredService<ImstCompanyGroupService>();

            var employeeData = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.Employ_Id_TBGSYS == userID).ConfigureAwait(false);
            var company = await companyService.GetListAsync(filter: f => f.CompanyID == employeeData.FirstOrDefault().Company_code).ConfigureAwait(false);
            var companyGroup = await companyGroupService.GetByPKAsync(company.FirstOrDefault().CompanyGroupID).ConfigureAwait(false);
            var resultList = new List<UserCompanyDto>();
            if (companyGroup.IsDefault == true)
            {
                var result = new UserCompanyDto();
                result.UserID = userID;
                result.MstCompanyGroupID = companyGroup.ID;
                result.CompanyGroupName = companyGroup.CompanyGroupName;
                resultList.Add(result);
            }
            var idxUserCompany = await serviceProvider.GetRequiredService<IidxUserCompanyService>().GetListAsync(filter: f => f.UserID == userID).ConfigureAwait(false);
            if (idxUserCompany.Any())
            {
                var companyGroupIdxList = await companyGroupService.GetListAsync(filter: f => idxUserCompany.Select(x => x.CompanyGroupID).Contains(f.ID)).ConfigureAwait(false);
                var companyGroupIdx = (from i in idxUserCompany
                                       join c in companyGroupIdxList on i.CompanyGroupID equals c.ID
                                       select new UserCompanyDto
                                       {
                                           UserID = i.UserID,
                                           MstCompanyGroupID = i.CompanyGroupID,
                                           CompanyGroupName = c.CompanyGroupName
                                       }).ToList();
                resultList.AddRange(companyGroupIdx);
            }
            return resultList;
        }
    }
}
