using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwBADownTime", Schema = "dbo")]
    public class vwBADownTime : ITenantAwareEntity, IAuditableEntity
    {
        public int ID { get; set; }
        public int trxBADownTimeCompanyID { get; set; }
        public string? RequestNumber { get; set; }
        public int? StatusID { get; set; }
        public string? OperatorID { get; set; }
        public string? Status { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public DateTime? PenaltyPeriod { get; set; }
        public string? Attachment { get; set; }
        public string? Remarks { get; set; }
        public string? ActivityOwner { get; set; }
        public string? CompanyID { get; set; }
        public string? InvNo { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? SubmitBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
