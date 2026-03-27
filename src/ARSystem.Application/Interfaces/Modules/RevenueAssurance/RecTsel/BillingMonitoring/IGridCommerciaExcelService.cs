
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ClosedXML.Excel;
using System.IO;
using System.Threading.Tasks;
namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring
{   
    public interface IGridCommerciaExcelService
    {
        Task<MemoryStream> ExportExcelAsync(dtBillingMonitoring filter);
    }
}