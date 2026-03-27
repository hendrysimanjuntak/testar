using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IDocumentService
    {
        Task<DocumentDto> GetData(int trxStopAccrueID);
        Task<bool> Download(int trxStopAccrueID);
        Task<trxStopAccrue> SubmitSignedDocument(int trxStopAccrueID, IFormFile? doc, DateTime signDate);
        Task SendEmail(int trxStopAccrueID);
    }
}
