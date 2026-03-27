using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwRAFTTHRTIOTCEligibles", Schema = "dbo")]
    public class vwRAFTTHRTIOTCEligibles
    {
        [Key]
        public long ID { get; set; }
        public string? WOID { get; set; }
        public string? SONumber { get; set; }
        public string? Term { get; set; }

        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }

        public string? HomepassID { get; set; }
        public string? ConnectivityStatus { get; set; }

        public int? RegionID { get; set; }
        public string? RegionName { get; set; }

        public int? ProvinceID { get; set; }
        public string? ProvinceName { get; set; }

        public int? ResidenceID { get; set; }
        public string? ResidenceName { get; set; }

        public DateTime? ConnectedDate { get; set; }
        public DateTime? DismantledDate { get; set; }
        public decimal? ConnectedPrice { get; set; }
        public decimal? DismantledPrice { get; set; }
    }
}

