using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ClosedXML.Excel;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive
{
    public interface IBAPSReceiveGetSONumberService
    {
        Task<List<vwBAPSReceive>> GetSONumber(IEnumerable<IXLRangeRow> rows);
    }
}
