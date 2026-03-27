using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;

namespace ARSystem.Application.Services.Modules.FIN.ARD.BAPSReceive
{
    public class BAPSReceiveGetSONumberService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBAPSReceiveGetSONumberService
    {
        public async Task<List<vwBAPSReceive>> GetSONumber(IEnumerable<IXLRangeRow> rows)
        {
            List<vwBAPSReceive> previewResult = new List<vwBAPSReceive>();
            string errorMessage = string.Empty;
            foreach (var row in rows)
            {
                vwBAPSReceive preview = new vwBAPSReceive();
                preview.SONumber = row.Cell(1).GetString();
                previewResult.Add(preview);
            }
            return previewResult;
        }
    }
}
