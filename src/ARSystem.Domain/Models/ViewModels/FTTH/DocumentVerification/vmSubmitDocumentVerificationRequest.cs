using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.FTTH.DocumentVerification
{
    public class vmSubmitDocumentVerificationRequest
    {
        public string SoNumber { get; set; }          
        public string CustomerWoId { get; set; }      
        public string FinalAction { get; set; }

        public List<SubmitDocumentVerificationItemDto> Items { get; set; }

    }

    public class SubmitDocumentVerificationItemDto
    {
        public string Document { get; set; }   
        public string Status { get; set; }     
        public string Remarks { get; set; }    
    }
}
