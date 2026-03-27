using ARSystem.Application.Services.Entities;
using ARSystem.Domain.Models.ViewModels.Email;

namespace ARSystem.Application.Interfaces.Modules.EmailHelper
{
    public interface IEmailService
    {
        Task Send(string strUserID, vmEmailSender _vmEmailSender);
    }
}
