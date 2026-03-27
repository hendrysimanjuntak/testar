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
    [Table("vwStopAccrueThreshold", Schema = "dbo")]
    public class vwStopAccrueThreshold : IAuditableEntity, ITenantAwareEntity
    {
        [Column("ID")]
        public int ID { get; set; }

        [Column(TypeName = "decimal(18, 2)")] 
        public decimal Amount { get; set; }

        [StringLength(100)] 
        public string? Directorate { get; set; }
        public string? DirectorateName { get; set; }
        public int? PeriodYear { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
    }
}
