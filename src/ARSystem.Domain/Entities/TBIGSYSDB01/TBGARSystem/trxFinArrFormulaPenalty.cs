using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFinArrFormulaPenalty", Schema = "dbo")]
    public class trxFinArrFormulaPenalty : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [StringLength(20)]
        public string? CompanyID { get; set; }

        [StringLength(20)]
        public string? CustomerID { get; set; }

        [StringLength(50)]
        public string? DueDate { get; set; }

        [StringLength(50)]
        public string? PenaltyType { get; set; }

        public double? PercentageMaxPenalty { get; set; }

        [StringLength(5)]
        public string? Numerator { get; set; }

        [StringLength(5)]
        public string? Denominator { get; set; }

        public string? Description { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}

