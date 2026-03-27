using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwARProcessDetailSONumber", Schema = "dbo")]
    public class vwARProcessDetailSONumber : ITenantAwareEntity, IAuditableEntity
    {
        public long ID { get; set; }
        public long InvoiceID { get; set; }
        public string SONumber { get; set; }
        public string SiteID { get; set; }
        public string SiteName { get; set; }
        public int Term { get; set; }
        public decimal BaseLeasePrice { get; set; }
        public decimal ServicePrice { get; set; }
        public decimal TotalAmount { get; set; }
        public int? MstCompanyGroupID { get ; set ; }
        public int? MstCompanyID { get ; set ; }
        public DateTime? CreatedDate { get ; set ; }
        public string? CreatedBy { get ; set ; }
        public DateTime? UpdatedDate { get ; set ; }
        public string? UpdatedBy { get ; set ; }
        public bool? IsActive { get ; set ; }
    }
}
