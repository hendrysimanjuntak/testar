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
    [Table("trxStopAccrueSONumberUploaded", Schema = "dbo")]
    public class trxStopAccrueSONumberUploaded : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public int? TrxStopAccrueID { get; set; }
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
    }
}
