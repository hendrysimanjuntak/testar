using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ClosedXML.Excel;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueValidateSONumberService
    {
        Task<List<vmStopAccrueAmountPreview>> ValidateAmount(IEnumerable<IXLRangeRow> rows, int requestTypeID, string TenantTypeCategory);
        Task<List<vmStopAccrueAmountPreview>> ValidateSONumb(IEnumerable<IXLRangeRow> rows);
    }
}
