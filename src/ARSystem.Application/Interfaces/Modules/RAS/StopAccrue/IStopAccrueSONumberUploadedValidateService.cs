using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.TBIGSYSDB01.TBGARSystem
{
    public interface IStopAccrueSONumberUploadedValidateService
    {
        Task<IEnumerable<vmStopAccrueAmountPreview>> ValidateSONumber(int trxStopAccrueID);
    }
}
