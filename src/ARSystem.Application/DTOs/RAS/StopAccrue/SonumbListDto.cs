using ARSystem.Domain.Models.Datatables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class SonumbListDto 
    {
        public string SoNumber { get; set; }
        public string SiteName { get; set; }
        public string CompanyID { get; set; }
        public string SiteID { get; set; }
        public string CustomerID { get; set; }
        public string? CustomerSiteID { get; set; }
        public string CustomerSiteName { get; set; }
        public DateTime? RFIDone { get; set; }
        public string SiteType { get; set; }
        public string? SiteTypeID { get; set; }
        public int? RegionID { get; set; }
        public string RegionName { get; set; }
        public int? ProductID { get; set; }
        public string Product { get; set; }
    }
}
