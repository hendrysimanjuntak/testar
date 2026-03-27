using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHDashboardBilling", Schema = "dbo")]
    public class trxFTTHDashboardBilling
    {
        [Key]
        [Column(TypeName = "varchar(100)")]
        public string HomepassId { get; set; } = null!;

        [Column(TypeName = "varchar(10)")]
        public string CustomerId { get; set; } = null!;

        public int TenantStatusId { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? TenantStatusName { get; set; } = null!;

        public DateTime? RFADate { get; set; }
        public int RFAYear { get; set; }
        public int RFAMonth { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? ApprovalStatus { get; set; } = null!;
        [Column(TypeName = "numeric(18, 2)")]
        public decimal? Tier1Amount { get; set; } = null!;
        [Column(TypeName = "numeric(18, 2)")]
        public decimal? Tier2Amount { get; set; } = null!;
    }
}

