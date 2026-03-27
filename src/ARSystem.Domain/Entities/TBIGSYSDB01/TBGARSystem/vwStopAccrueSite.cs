using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwStopAccrueSite", Schema = "dbo")]
    public class vwStopAccrueSite
    {
        [Key]
        [Column("SoNumber")]
        public string SoNumber { get; set; }

        [Column("CompanyID")]
        public string CompanyID { get; set; }

        [Column("SiteName")]
        public string SiteName { get; set; }

        [Column("SiteID")]
        public string SiteID { get; set; }

        [Column("CustomerID")]
        public string? CustomerID { get; set; }
        [Column("TenancyWeight")]
        public decimal? TenancyWeight { get; set; }

        [Column("RFIDone")]
        public DateTime? RFIDone { get; set; }

        [Column("DismantleDate")]
		public DateTime? DismantleDate { get; set; }

		[Column("EndBapsDate")]
        public DateTime? EndBapsDate { get; set; }

        [Column("ProductID")]
        public int? ProductID { get; set; }

        [Column("Product")]
        public string? Product { get; set; }
        [Column("STIPID")]
        public int? STIPID { get; set; }
        [Column("STIPDescription")]
        public string? STIPDescription { get; set; }
    }
}
