using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Infrastructure.Data;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using System.Data;

namespace ARSystem.Application.Services.Modules.RAS.StopAccrue
{
    public class StopAccrueSiteService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : IStopAccrueSiteService
    {
        public Task<(List<SonumbListDto>, int Total, int Filtered)> GetGrid(IParamSearch paramSearch)
        {
            throw new NotImplementedException();
        }

        public (List<SonumbListDto>, int TotalCount, int FilterCount) GetSiteList(List<string> SONumbers)
        {
            var parameters = new DynamicParameters();

            // Parameter input
            parameters.Add("@SearchTerm", string.Join(',', SONumbers));
            parameters.Add("@PageNumber", 1);
            parameters.Add("@PageSize", 10);

            // Parameter output
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@FilteredCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result = serviceProvider.GetRequiredService<IBaseService<SonumbListDto>>().ExecuteStoredProcedureQuery<SonumbListDto>("dbo.uspStopAccrueSONumberAsset", parameters);
            int totalCount = parameters.Get<int>("@TotalCount");
            int filteredCount = parameters.Get<int>("@FilteredCount");

            return (result.ToList(), totalCount, filteredCount);
        }
        public DataTablesResponse<SonumbListDto> GetGridCustom(string SearchTerm, int? PageNumber, int? PageSize)
        {
            var parameters = new DynamicParameters();

            // Parameter input
            parameters.Add("@SearchTerm", SearchTerm);
            parameters.Add("@PageNumber", PageNumber ?? 1);
            parameters.Add("@PageSize", PageSize ?? 10);

            // Parameter output
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@FilteredCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result = serviceProvider.GetRequiredService<IBaseService<SonumbListDto>>().ExecuteStoredProcedureQuery<SonumbListDto>("dbo.uspStopAccrueSONumberAsset", parameters);
            int totalCount = parameters.Get<int>("@TotalCount");
            int filteredCount = parameters.Get<int>("@FilteredCount");

            return new DataTablesResponse<SonumbListDto>()
            {
                RecordsTotal = totalCount,
                RecordsFiltered = filteredCount,
                Data = result.ToList(),
            };
        }

        public async Task<List<SonumbListDto>> GetListAsync(string? CompanyID, string? OperatorID, int? Year)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@CompanyID", CompanyID ?? null),
                new SqlParameter("@OperatorID", OperatorID ?? null),
                new SqlParameter("@Year", Year ?? 0),
            };
            var result = await serviceProvider.GetRequiredService<IBaseService<SonumbListDto>>().ExecuteStoredProcedureQueryAsync("dbo.uspStopAccrueSONumberListTest", parameters);
            return result.ToList();
        }
        public List<SonumbListDto> GetListCustom(string? CompanyID, string? OperatorID, int? Year)
        {

            var parameters = new DynamicParameters();

            // Parameter input
            parameters.Add("@CompanyID", CompanyID ?? "");
            parameters.Add("@OperatorID", OperatorID ?? "");
            parameters.Add("@Year", Year ?? 0);
            var result = serviceProvider.GetRequiredService<IBaseService<SonumbListDto>>().ExecuteStoredProcedureQuery<SonumbListDto>("dbo.uspStopAccrueSONumberListTest", parameters);
            return result.ToList();
        }
    }
}
