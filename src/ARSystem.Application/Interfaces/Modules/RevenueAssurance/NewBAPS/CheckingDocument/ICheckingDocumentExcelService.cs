using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS;
using ClosedXML.Excel;
using System.IO;
using System.Threading.Tasks;
namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.CheckingDocument
{   
    public interface ICheckingDocumentExcelService
    {
        Task<MemoryStream> ExportExcelAsync(dtGridFilterRequest filter);
    }
}