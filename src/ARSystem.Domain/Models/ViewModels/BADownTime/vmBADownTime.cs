using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.BADownTime
{
    
    public class vmBADownTime 
    {
        public string? CompanyID { get; set; }
        public string? OperatorID { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public DateTime? PenaltyPeriod { get; set; }
        public string? Remarks { get; set; }
        public string? RemarksReq { get; set; }
        public int? ID { get; set; }
        public long trxBADownTimeCompanyID { get; set; }
        public string? RequestNumber { get; set; }
        public int StatusID { get; set; }
        //public string? Attachment { get; set; }
        public IFormFile? Attachment { get; set; }
        public string? ActivityOwner { get; set; }
        public List<int>? InvNo { get; set; }
        public List<trxBADownTime>? ListBADownTime { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
