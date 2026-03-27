using ARSystem.Application.DTOs.RAS.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueDirectorateService
    {
        List<StopAccrueDirectorateDto> GetList();
    }
}
