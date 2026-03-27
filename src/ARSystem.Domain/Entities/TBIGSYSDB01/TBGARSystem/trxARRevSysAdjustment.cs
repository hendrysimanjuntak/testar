using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxARRevSysAdjustment", Schema = "dbo")]
    public class trxARRevSysAdjustment
    //public class trxARRevSysAdjustment : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int? RemarksAdjustmentID { get; set; }

        [StringLength(50)]
        public string? SoNumber { get; set; }

        [Column(TypeName = "numeric(9,2)")]
        public decimal? Amount { get; set; }

        [StringLength(50)]
        public string? MonthPeriod { get; set; }

        public int? MonthPeriodNumber { get; set; }

        public int? YearPeriod { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(50)]
        public string? ModifiedBy { get; set; }

        public int? StipSiro { get; set; }
    }
}
