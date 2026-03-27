using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAUKReview;
using ClosedXML.Excel;
using System.IO;
using System.Threading.Tasks;
namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview
{   
    public interface IBAUKReviewExcelService
    {
        Task<MemoryStream> ExportExcelAsync(dtGridBAUKReview filter);
    }
}