using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.StopAccrue
{
    public class vmApprovalExceptionSONumbExceptionDetail
    {
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public decimal? LeasePrice { get; set; }
        public decimal? MaintenancePrice { get; set; }
        public decimal? CapexAmount { get; set; }
    }
}
