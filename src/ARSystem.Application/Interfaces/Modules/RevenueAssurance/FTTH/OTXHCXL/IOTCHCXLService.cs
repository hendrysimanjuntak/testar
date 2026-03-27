using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTXHCXL
{
    public interface IOTCHCXLService
    {
        Task<IEnumerable<vwRAFTTHOTCHeader>> Summary(vmFTTHOTCHXCL vmFTTHOTCHXCL);
        Task<byte[]> ExportExcel(vmFTTHOTCHXCL vmFTTHOTCHXCL);
        Task<bool> DeletePO(vmDeletePO vmDeletePO);
    }
}