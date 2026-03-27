using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxStopAccrueCriteriaSONumber", Schema = "dbo")]
    public class trxStopAccrueCriteriaSONumber : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public int TrxStopAccrueCriteriaID { get; set; }

        [StringLength(50)]
        public string? SONumber { get; set; }

        [Column(TypeName = "decimal(22, 2)")]
        public decimal? RevenueAmount { get; set; }

        [Column(TypeName = "decimal(22, 2)")]
        public decimal? AdjustmentRevenue { get; set; }

        [Column(TypeName = "decimal(22, 2)")]
        public decimal? CapexAmount { get; set; }
        
        [Column(TypeName = "decimal(22, 2)")]
        public decimal? CompensationAmount { get; set; }
        public DateTime? DismantleDate { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int? TrxStopAccrueID { get; set; }
    }

}
