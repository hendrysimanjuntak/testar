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
    [Table("vwRANewBAUKReview", Schema = "dbo")]
    public class vwRANewBAUKReview : ITenantAwareEntity, IAuditableEntity
    {
        public long ID { get; set; }
        public string? SONumber { get; set; }
        public string? Customer { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? CustomerSiteID { get; set; }
        public string? SiteNameCustomer { get; set; }
        public string? CompanyID { get; set; }
        public int? SIRO { get; set; }
        public string? STIPNumber { get; set; }
        public int? STIPCategory { get; set; }
        public string? Product { get; set; }
        public int? ProductID { get; set; }
        public string? MLANumber { get; set; }
        public DateTime? MLADate { get; set; }
        public string? BAUKNumber { get; set; }
        public DateTime? BAUKDate { get; set; }
        public decimal? FOLength { get; set; }
        public int? ActivityID { get; set; }
        public DateTime? BAKDate { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
