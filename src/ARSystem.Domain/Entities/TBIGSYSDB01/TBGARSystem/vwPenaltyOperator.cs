using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;


namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwPenaltyOperator", Schema = "dbo")]
    public class vwPenaltyOperator : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public int ID { get; set; }
        public string? OperatorID { get; set; }
        public string? CustomerID { get; set; }
        public decimal? Dpp { get; set; }                     // ← from numeric
        public decimal? PenaltyKeterlambatan { get; set; }    // ← from numeric
        public double? Percentage { get; set; }               // ← from float
        public double? PercentageAll { get; set; }            // ← from float
        public int? Year { get; set; }
        public int? Month { get; set; }
        public string? StatusID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
