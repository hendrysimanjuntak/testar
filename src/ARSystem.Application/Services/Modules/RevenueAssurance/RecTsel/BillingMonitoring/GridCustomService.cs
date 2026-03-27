
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ClosedXML.Excel;
using System.Data;
using System.IO;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring;
using ARSystem.Infrastructure.Data;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Application.DTOs.RevenueAssurance.BillingMonitoring;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using ARSystem.Application.Interfaces.Entities;
using Castle.Core.Resource;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.BillingMonitoring
{
    public class GridCustomService(IServiceProvider serviceProvider) : IGridCustomService
    {
        // private readonly IvwRABillingMonitoringService _billingMonitoringService;

        //public GridCustomService(IvwRABillingMonitoringService billingMonitoringService)
        //{
        //    // _billingMonitoringService = billingMonitoringService;
        //}
        //    public class GridCustomService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : IGridCustomService
        //{
        //    DataTablesResponse<BillingMonitoringDto> IGridCustomService.GetGridCustom(dtBillingMonitoring filter)
        //    {
        //        throw new NotImplementedException();
        //    }

        public DataTablesResponse<BillingMonitoringDto> GetGridCustom(dtBillingMonitoring filter) //string SearchTerm, int? PageNumber, int? PageSize
        {
            var parameters = new DynamicParameters();

            // Parameter input
            parameters.Add("@CompanyID", filter.CompanyID);
            parameters.Add("@CustomerID", filter.CustomerID);
            parameters.Add("@ProductTypeID", filter.ProductTypeID);
            parameters.Add("@RegionID", filter.RegionID);
            parameters.Add("@SONumber", filter.SONumber);
             
            // Parameter input default
            parameters.Add("@SearchTerm", filter.Search.Value);
            parameters.Add("@PageNumber", filter.Start + 1);
            parameters.Add("@PageSize", filter.Length);

            // Parameter output
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@FilteredCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result = serviceProvider.GetRequiredService<IBaseService<BillingMonitoringDto>>().ExecuteStoredProcedureQuery<BillingMonitoringDto>("dbo.uspBillingMonitoringGridCustom", parameters);
            int totalCount = parameters.Get<int>("@TotalCount");
            int filteredCount = parameters.Get<int>("@FilteredCount");

            return new DataTablesResponse<BillingMonitoringDto>()
            {
                RecordsTotal = totalCount,
                RecordsFiltered = filteredCount,
                Data = result.ToList(),
            };
        }
    }
}
