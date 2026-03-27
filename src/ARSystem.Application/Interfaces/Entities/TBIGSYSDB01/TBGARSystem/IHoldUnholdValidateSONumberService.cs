using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;
using ClosedXML.Excel;


namespace ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem
{
    public interface IHoldUnholdValidateSONumberService
    {
        Task<List<vmHoldUnholdPreview>> ValidateAmount(IEnumerable<IXLRangeRow> rows); 
    }
}
