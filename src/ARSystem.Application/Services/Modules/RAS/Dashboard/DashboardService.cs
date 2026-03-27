using ARSystem.Application.Interfaces;
using ARSystem.Infrastructure.Data;
using ARSystem.Application.Interfaces.Entities;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using ARSystem.Application.Interfaces.Modules.RAS.Dashboard;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using System.Globalization;
using System.Linq.Expressions;
using ARSystem.Application.DTOs.Dashboard.StopAccrue;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ARSystem.Application.Services.Modules.RAS.Dashboard
{
    public class DashboardService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IDashboardService
    {
        public async Task<List<DashboardDto>> GetData(string? directorateCode, int? RequestStatus, string? StartDate, string? EndDate, string? RequestNumber, string? GroupBy)
        {
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(directorateCode))
                parameters.Add("@DirectorateCode", directorateCode);

            if (RequestStatus.HasValue)
                parameters.Add("@RequestStatus", RequestStatus.Value);

            if (!string.IsNullOrWhiteSpace(StartDate))
                parameters.Add("@StartDate", StartDate);

            if (!string.IsNullOrWhiteSpace(EndDate))
                parameters.Add("@EndDate", EndDate);

            if (!string.IsNullOrWhiteSpace(RequestNumber))
                parameters.Add("@RequestNumber", RequestNumber);

            if (!string.IsNullOrWhiteSpace(GroupBy))
                parameters.Add("@GroupBy", GroupBy);

            var baseService = serviceProvider.GetRequiredService<IBaseService<DashboardDto>>();
            var result = await Task.Run(() =>
                baseService.ExecuteStoredProcedureQuery<DashboardDto>(
                    "dbo.uspStopAccrueDashboardLeadtime", parameters
                )
            );

            return result.ToList();
        }
        public async Task<List<vwStopAccrueRequestNumberList>> GetRequestNumber(string? directorateCode, int? RequestStatus, string? StartDate, string? EndDate)
        {
            var service = serviceProvider.GetRequiredService<IvwStopAccrueRequestNumberListService>();
            Expression<Func<vwStopAccrueRequestNumberList, bool>> customFilter = f => true;
            if (!string.IsNullOrWhiteSpace(directorateCode))
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.DirectorateCode == directorateCode)!;
            }
            if (RequestStatus.HasValue)
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.StatusID == RequestStatus)!;
            }
            if (!string.IsNullOrWhiteSpace(StartDate) && !string.IsNullOrWhiteSpace(EndDate))
            {
                if (DateTime.TryParseExact(StartDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(EndDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    customFilter = service.CombineFiltersHelper(customFilter,
                        f => f.CreatedDate.HasValue &&
                             f.CreatedDate.Value.Date >= startPeriod.Date &&
                             f.CreatedDate.Value.Date <= endPeriod.Date)!;
                }
            }

            var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);

            return result.ToList();
        }

        public async Task<List<vwStopAccrueDashboardExportBySONumber>> GetExportBySONumber(string? startDate, string? endDate, int? requestStatus, string? directorate, string? requestNumber)
        {
            var service = serviceProvider.GetRequiredService<IvwStopAccrueDashboardExportBySONumberService>();
            Expression<Func<vwStopAccrueDashboardExportBySONumber, bool>> customFilter = f => true;
            if (!string.IsNullOrWhiteSpace(requestNumber))
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.RequestNumber == requestNumber)!;
            }
            if (!string.IsNullOrWhiteSpace(directorate))
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.DirectorateCode == directorate)!;
            }
            if (requestStatus.HasValue)
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.RequestStatus == requestStatus)!;
            }
            if (!string.IsNullOrWhiteSpace(startDate) && !string.IsNullOrWhiteSpace(endDate))
            {
                if (DateTime.TryParseExact(startDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(endDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    customFilter = service.CombineFiltersHelper(customFilter,
                        f => f.CreatedDate.HasValue &&
                             f.CreatedDate.Value.Date >= startPeriod.Date &&
                             f.CreatedDate.Value.Date <= endPeriod.Date)!;
                }
            }

            var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);
            return result.OrderByDescending(o => o.RequestNumber).ToList();
        }
        public async Task<IEnumerable<dynamic>> GetExportByRequestNumber(string? startDate, string? endDate, string? directorate, string? requestNumber)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", startDate);
            parameters.Add("@EndDate", endDate);
            parameters.Add("@RequestStatus", null);
            parameters.Add("@DirectorateCode", directorate);
            parameters.Add("@RequestNumber", requestNumber);

            var baseService = serviceProvider.GetRequiredService<IBaseService<dynamic>>();
            var result = await Task.Run(() =>
                baseService.ExecuteStoredProcedureQueryDynamic(
                    "dbo.uspStopAccrueDashboardExportByRequestNumber",
                    parameters
                )
            );
            return result.ToList();
        }
    }
}
