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
    public class vmFTTHDashboardSummaryDocumentVerification
    {
        public string? Customer { get; set; }           
        public string? ApprovalStatus { get; set; }       

        public string? SoNumber { get; set; }            
        public string? InstallationStatus { get; set; }   

        public string? TbigWoId { get; set; }             
        public DateTime? InstallationDate { get; set; }  

        public string? CustomerWoId { get; set; }
        public DateTime? StartLeaseDate { get; set; }     

        public string? HomepassId { get; set; }
        public DateTime? EndLeaseDate { get; set; }       

        public int? DeploymentBatch { get; set; }
        public IFormFile? FileUpload { get; set; }

    }
}
