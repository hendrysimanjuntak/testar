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

namespace ARSystem.Domain.Models.ViewModels.ReconcileInput
{
    public class vmEditReconcileInput
    {
        public long ID { get; set; }
        public long trxReconcileID { get; set; }
        public string? CompanyID { get; set; }
        public string? OperatorID { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public DateTime? PenaltyPeriod { get; set; }
        public string? Remarks { get; set; }
        public string? RemarksReq { get; set; }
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

        //Amount
        public decimal? AdditionalAmount { get; set; }
        public decimal? InflationAmount { get; set; }
        public decimal? DeductionAmount { get; set; }

        //Additional
        public string? LineOA { get; set; }
        public string? LineOAReff { get; set; }
        public string? RegionalCustomer { get; set; }
        public string? SOW { get; set; }
        public string? POReffTsel { get; set; }
        public string? KeteranganPLN { get; set; }
        public string? KeteranganMBP { get; set; }

        //Invoice Information
        public string? MLANumber { get; set; }
    }
}
