using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstPrice")]
    public class mstPrice
    {
        [Key]
        public int PriceID { get; set; }

        [Required, StringLength(5)]
        public string CompanyID { get; set; }

        [Required, StringLength(20)]
        public string CustomerID { get; set; }

        public int? RegionID { get; set; }

        [StringLength(5)]
        public string ProductIDLegacy { get; set; }

        [StringLength(10)]
        public string TowerTypeID { get; set; }

        [StringLength(5)]
        public string SiteTypeID { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? HeightMin { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? HeightMax { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? First5Year { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? After5Year { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? First10Year { get; set; }

        [StringLength(100)]
        public string MCPFOPaymentType { get; set; }

        public int? MCPFOCore { get; set; }

        public int? MCPFORRU { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOFirst5YearBaseLease { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOFirst5YearOM { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOFirst5YearFO { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOAfter5YearBaseLease { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOAfter5YearOM { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOAfter5YearFO { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOFirst10YearBaseLease { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOFirst10YearOM { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPFOFirst10YearFO { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPNonFOFirstYear { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPNonFOSecondYear { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? MCPNonFOThirdToTenYear { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? OMPrice { get; set; }
    }
}
