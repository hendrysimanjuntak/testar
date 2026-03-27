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
    [Table("vwRABillingMonitoring", Schema = "dbo")]
    public class vwRABillingMonitoring: ITenantAwareEntity
    {
        public int? ID { get; set; }
        public string? SONumber { get; set; }
        public string? CustomerID { get; set; }
        public string? CustomerName { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? CustomerSiteID { get; set; }
        public string? CustomerSiteName { get; set; }
        public string? CompanyInvoiceId { get; set; }
        public string? CompanyInvoice { get; set; }
        public int? ProductTypeID { get; set; }
        public string? ProductType { get; set; }
        public string? STIPCategory { get; set; }
        public int? RegionID { get; set; }
        public string? RegionName { get; set; }
        public string? RevenueStatus { get; set; }
        public string? DeviceStatus { get; set; }
        public string? SiteStatus { get; set; }
        public DateTime? LeaseStartDate { get; set; }
        public DateTime? LeaseEndDate { get; set; }
        public DateTime? LastInvoicePeriodStart { get; set; }
        public DateTime? LastInvoicePeriodEnd { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
    }
}