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
    [Table("stgBAPSAssetSites", Schema = "dbo")]
    public class stgBAPSAssetSites : ITenantAwareEntity
    {
        public int? ID { get; set; }
        public int? mstBAPSID { get; set; }
        public int? mstBapsTypeID { get; set; }
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public int? STIPSIRO { get; set; }
        public string? CustomerID { get; set; }
        public string? CustomerName { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CompanyInvoice { get; set; }
        public string? CustomerSiteID { get; set; }
        public string? CustomerSiteName { get; set; }
        public int? STIPCategoryID { get; set; }
        public string? STIPCategory { get; set; }
        public int? ProductTypeID { get; set; }
        public string? ProductType { get; set; }
        public int? RegionID { get; set; }
        public string? RegionName { get; set; }
        public string? NoIMB { get; set; }
        public decimal? RentalFeeBAPS { get; set; }
        public decimal? MaintenanceFeeBAPS { get; set; }
        public string? StatusSite { get; set; }
        public string? FieldType { get; set; }
        public string? TowerType { get; set; }
        public decimal? TowerHeight { get; set; }
        public decimal? BuildingHeight { get; set; }
        public string? TowerLeg { get; set; }
        public string? IronType { get; set; }
        public string? StatusDevice { get; set; }
        public string? StatusRevenue { get; set; }
        public DateTime? LastInvoicePeriodStart { get; set; }
        public DateTime? LastInvoicePeriodEnd { get; set; }
        public DateTime? LeaseStartDate { get; set; }
        public DateTime? LeaseEndDate { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
