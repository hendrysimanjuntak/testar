using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.Datatables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueSiteService
    {
        (List<SonumbListDto>, int TotalCount, int FilterCount) GetSiteList(List<string> SONumber);
        Task<(List<SonumbListDto>, int Total, int Filtered)> GetGrid(IParamSearch paramSearch);
        DataTablesResponse<SonumbListDto> GetGridCustom(string SearchTerm, int? PageNumber, int? PageSize);
        Task<List<SonumbListDto>> GetListAsync(string? CompanyID, string? OperatorID, int? Year);
        List<SonumbListDto> GetListCustom(string? CompanyID, string? OperatorID, int? Year);

    }
}
