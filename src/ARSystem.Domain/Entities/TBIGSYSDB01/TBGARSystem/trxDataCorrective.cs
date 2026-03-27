using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxDataCorrective", Schema = "dbo")]
    public class trxDataCorrective : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [StringLength(20)]
        public string? SONumber { get; set; }

        [StringLength(20)]
        public string? AdjusmentOthers { get; set; }

        [StringLength(50)]
        public string? RemarkAdjustment { get; set; }

        [StringLength(5)]
        public string? Message { get; set; }

        [StringLength(5)]
        public string? ValidationStatus { get; set; }

        [StringLength(20)]
        public string? GenerateType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? AmountAdjustment { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? Period { get; set; }
        public bool? IsActive { get; set; }
    }
}
