using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.StopAccrue
{
    public class vmStopAccrueAmountPreview
    {
        public long ID { get; set; }
        public int? TrxStopAccrueID { get; set; }
        public string? SONumber { get; set; }
        public decimal? RevenueAmount { get; set; }
        public decimal? CapexAmount { get; set; }
        public decimal? AdjustmentRevenue { get; set; }
        public decimal? CompensationAmount { get; set; }
        public string? ErrorMessage { get; set; }
        public string? WarningMessage { get; set; }
        public string? SiteName { get; set; }
        public string? CompanyID { get; set; }
        public string? SiteID { get; set; }
        public string? CustomerID { get; set; }
        public string? CustomerSiteID { get; set; }
        public string? CustomerSiteName { get; set; }
        public DateTime? RFIDone { get; set; }
        public DateTime? DismantleDate { get; set; }
        public DateTime? DismantleDateException { get; set; }
        public string? SiteType { get; set; }
        public string? SiteTypeID { get; set; }
        public int? RegionID { get; set; }
        public string? RegionName { get; set; }
        public int? ProductID { get; set; }
        public string? Product { get; set; }
        public string? Remarks { get; set; }
    }
}
