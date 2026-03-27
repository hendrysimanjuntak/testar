using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwPenaltyDeduction", Schema = "dbo")]
    public class vwPenaltyDeduction : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public int ID { get; set; }
        public int StatusID { get; set; }

        public string? RequestNumber { get; set; }

        public string? CompanyName { get; set; }

        public string? PenaltyAmount { get; set; }

        public string? InvNos { get; set; }
        public string? Customer { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? MstCompanyID { get; set; }

        public int? MstCompanyGroupID { get; set; }

        public bool? IsActive { get; set; }
    }
}
