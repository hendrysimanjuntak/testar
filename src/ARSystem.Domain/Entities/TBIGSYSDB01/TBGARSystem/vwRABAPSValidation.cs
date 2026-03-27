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
    [Table("vwRABAPSValidation", Schema = "dbo")]
    public class vwRABAPSValidation : ITenantAwareEntity, IAuditableEntity
    {
        public long ID { get; set; }
        public string? SONumber { get; set; }
        public string? Customer { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? SiteIDCustomer { get; set; }
        public string? SiteNameCustomer { get; set; }
        public DateTime? BAPSDate { get; set; }
        public string? CompanyAlias { get; set; }
        public string? CompanyName { get; set; }
        public int? SIRO { get; set; }
        public string? BAPSType { get; set; }
        public int? BAPSTypeID { get; set; }
        public string? STIPNumber { get; set; }
        public string? STIPCategory { get; set; }
        public string? Product { get; set; }
        public int? ProductID { get; set; }
        public DateTime? MLADate { get; set; }
        public string? MLANumber { get; set; }
        public string? BAUKNumber { get; set; }
        public DateTime? BAUKDate { get; set; }
        public string? PONumber { get; set; }
        public DateTime? POInputDate { get; set; }
        public DateTime? PODate { get; set; }
        //public DateTime? BAUKReviewCreatedDate { get; set; }
        public DateOnly? CreatedBAPSDate { get; set; }
        public int? Status { get; set; }
        public string? StatusName { get; set; }
        public long? trxARSONumberGroupID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
