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
    [Table("vwListSONumberReconcileInputTsel", Schema = "dbo")]
    public class vwListSONumberReconcileInputTsel : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long? ID { get; set; }
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? SiteNameCustomer { get; set; }
        public int? Siro { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? BaseLeasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ServicePrice { get; set; }
        public int? RevenueStatus { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public bool? IsActive { get; set; }
    }

}
