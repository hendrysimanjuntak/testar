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
    [Table("vwValidateDataCorrective", Schema = "dbo")]
    public class vwValidateDataCorrective
    {
        [Key]
        public string ID { get; set; } = string.Empty;
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public decimal? NormalRevenue { get; set; }
        public decimal? NetRevenue { get; set; }
        public decimal? BalanceAccrue { get; set; }
    }
}
