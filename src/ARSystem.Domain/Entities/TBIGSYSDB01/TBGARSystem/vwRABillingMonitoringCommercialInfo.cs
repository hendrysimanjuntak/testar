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
    [Table("vwRABillingMonitoringCommercialInfo", Schema = "dbo")]
    public class vwRABillingMonitoringCommercialInfo
    {
        public long? ID { get; set; }
        public int? BAPSID { get; set; }
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? CustomerSiteID { get; set; }
        public string? CustomerSiteName { get; set; }
        public string? CompanyID { get; set; }
        public string? CompanyName { get; set; }
        public string? Company { get; set; }
        public int? RegionID { get; set; }
        public string? RegionName { get; set; }
        public string? MLANumber { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public int? SIRO { get; set; }
        public int? Term { get; set; }
        public string? PONumber { get; set; }
        public DateTime? PODate { get; set; }
        public string? BAPSNumber { get; set; }
        public DateTime? BAPSDate { get; set; }
        public int? BAPSTypeID { get; set; }
        public string? BAPSType { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? TotalProrate { get; set; }
        public string? CompanyInvoice { get; set; }
        public string? CompanyAsset { get; set; }
        public DateTime? InvoiceStartDate { get; set; }
        public DateTime? InvoiceEndDate { get; set; }
        public int? BillingCycle { get; set; }
        public DateTime? SubmitRTIDate { get; set; }
        public DateTime? FinanceConfirmDate { get; set; }
        public DateTime? CreateInvoiceDate { get; set; }
        public DateTime? PostingInvoiceDate { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? StatusActivity { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? ContentType { get; set; }
        public bool? IsRTIExist { get; set; }
    }
}