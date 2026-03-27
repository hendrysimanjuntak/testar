using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstSite", Schema = "dbo")]
    public class mstSite
    {
        [Key]
        [StringLength(15)]
        public string SiteID { get; set; }

        [StringLength(255)]
        public string SiteName { get; set; }

        public int? ProductSiteID { get; set; }

        public int? ResidenceID { get; set; }

        public decimal? LatitudeMarketing { get; set; }

        public decimal? LongitudeMarketing { get; set; }

        public decimal? LatitudeSitac { get; set; }

        public decimal? LongitudeSitac { get; set; }

        [StringLength(5)]
        public string SiteTypeID { get; set; }

        [StringLength(10)]
        public string TowerTypeID { get; set; }

        public decimal? Height { get; set; }

        public int? IronTypeID { get; set; }

        public int? LegID { get; set; }

        public decimal? LandSizeLength { get; set; }

        public decimal? LandSizeWidth { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string UpdatedBy { get; set; }
    }
}
