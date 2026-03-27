using ARSystem.Application.DTOs.Dashboard.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.RAS.Dashboard
{
    public interface IDashboardService
    {
        Task<List<DashboardDto>> GetData(string? directorateCode, int? RequestStatus, string? StartDate, string? EndDate, string? RequestNumber, string? GroupBy);
        Task<List<vwStopAccrueRequestNumberList>> GetRequestNumber(string? directorateCode, int? RequestStatus, string? StartDate, string? EndDate);
        Task<List<vwStopAccrueDashboardExportBySONumber>> GetExportBySONumber(string? startDate, string? endDate, int? requestStatus, string? directorate, string? requestNumber);
        Task<IEnumerable<dynamic>> GetExportByRequestNumber(string? startDate, string? endDate, string? directorateCode, string? requestNumber);
    }
}
