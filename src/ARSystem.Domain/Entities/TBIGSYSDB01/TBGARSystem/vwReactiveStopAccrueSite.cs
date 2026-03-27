using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwReactiveStopAccrueSite", Schema = "dbo")]
    public class vwReactiveStopAccrueSite
    {
        [Key] // Assuming SoNumber is the unique key; change as necessary
        [Column("SoNumber")]
        public string SoNumber { get; set; }

        [Column("SiteName")]
        public string SiteName { get; set; }

        [Column("CompanyID")]
        public string CompanyID { get; set; }

        [Column("SiteID")]
        public string SiteID { get; set; }

        [Column("CustomerID")]
        public string CustomerID { get; set; }

        [Column("CustomerSiteID")]
        public string? CustomerSiteID { get; set; }

        [Column("CustomerSiteName")]
        public string CustomerSiteName { get; set; }

        [Column("RFIDone")]
        public DateTime? RFIDone { get; set; }

        [Column("SiteType")]
        public string SiteType { get; set; }

        [Column("SiteTypeID")]
        public string? SiteTypeID { get; set; }

        [Column("RegionID")]
        public int? RegionID { get; set; }

        [Column("RegionName")]
        public string RegionName { get; set; }

        [Column("ProductID")]
        public int? ProductID { get; set; }

        [Column("Product")]
        public string Product { get; set; }
    }
}
