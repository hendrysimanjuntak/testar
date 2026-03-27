using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwRAFTTHRTIData", Schema = "dbo")]
    public class vwRAFTTHRTIData
    {
        [Key]
        public long Id { get; set; }   // bigint ✔

        public string SONumber { get; set; } = null!;

        public int? DeploymentBatch { get; set; } // int ✔

        public string DGName { get; set; } = null!;

        public int? TotalHomepass { get; set; }   // int ✔
        public int? TotalConnected { get; set; }  // int ✔
        public int? TotalCluster { get; set; }    // int ✔

        public string? StartInvoiceDate { get; set; }
        public string? EndInvoiceDate { get; set; }
        public string? StartLeaseDate { get; set; }
        public string? EndLeaseDate { get; set; }

        public string StatusId { get; set; } = null!;
        public string StatusDescription { get; set; } = null!;

        public int Term { get; set; } 

        public string? SubmitDate { get; set; }

        public decimal MinimumCommitment { get; set; } 

        public decimal? PercentageHomeConnected { get; set; }

        public decimal Tiering2Limit { get; set; }
        public decimal Tiering1 { get; set; }
        public decimal Tiering2 { get; set; }

        public decimal Tiering1Amount { get; set; }
        public decimal Tiering2Amount { get; set; }

        public decimal? TotalAmount { get; set; } 
        public decimal? Tiering1BasePrice { get; set; }
        public decimal? Tiering2BasePrice { get; set; }
        public string? RESlipNumber { get; set;  }
        public string Remarks { get; set; } = null!;

        public string ReturnCategory { get; set; } = null!;
    }
}

