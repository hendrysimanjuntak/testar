using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("logFinArrHoldUnhold", Schema = "dbo")]
    public class logFinArrHoldUnhold : ITenantAwareEntity, IAuditableEntity

    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public int? trxFinArrHoldUnholdID { get; set; }

        [Required]
        public string? RequestType { get; set; }

        [StringLength(10)]
        public string? Activity { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}