
using ARSystem.Application.DTOs.RevenueAssurance.BillingMonitoring;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ClosedXML.Excel;
using System.IO;
using System.Threading.Tasks;


namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring
{
    public interface IGridCustomService
    {
        DataTablesResponse<BillingMonitoringDto> GetGridCustom(dtBillingMonitoring filter); // string SearchTerm, int? PageNumber, int? PageSize)
    }
}
