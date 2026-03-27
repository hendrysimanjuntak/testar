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
    [Table("vwRABillingMonitoringTenantInfo", Schema = "dbo")]
    public class vwRABillingMonitoringTenantInfo
    {
            public int? ID { get; set; }
            public string? SONumber { get; set; }
            public string? SiteID { get; set; }
            public string? SiteName { get; set; }
            public string? CustomerSiteID { get; set; }
            public string? CustomerSiteName { get; set; }
            public string? CompanyID { get; set; }
            public string? CompanyName { get; set; }
            public int? RegionID { get; set; }
            public string? RegionName { get; set; }
            public int? ProvinceID { get; set; }
            public string? ProvinceName { get; set; }
            public int? ResidenceID { get; set; }
            public string? ResidenceName { get; set; }
            public string? Address { get; set; }
            public decimal? Longitude { get; set; }
            public decimal? Latitude { get; set; }
            public int? ProductTypeID { get; set; }
            public string? ProductType { get; set; }
            public string? SOWCustomer { get; set; }
            public string? STIPType { get; set; }
            public string? FieldType { get; set; }
            public string? ShelterType { get; set; }
            public string? NoIMB { get; set; }
            public decimal? RentalFeeBAPS { get; set; }
            public decimal? MaintenanceFeeBAPS { get; set; }
            public string? SiteStatus { get; set; }
            public string? RevenueStatus { get; set; }
            public string? TenantStatus { get; set; }
    }
}