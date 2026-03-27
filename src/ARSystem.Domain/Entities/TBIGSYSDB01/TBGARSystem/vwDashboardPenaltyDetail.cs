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
    [Table("vwDashboardPenaltyDetail", Schema = "dbo")]
    public class vwDashboardPenaltyDetail
    {
        [Key]
        public int ID { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? InvoiceNumber { get; set; }

        [Column(TypeName = "varchar(20)")]
        public string? Company { get; set; }

        [Column(TypeName = "varchar(20)")]
        public string? CustomerID { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReceiptDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? DueDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? PaidDate { get; set; }

        [Column(TypeName = "varchar(5)")]
        public string? Aging { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? DPP { get; set; }

        [Column(TypeName = "float")]
        public double? MaxPercentagePenaltyToDPP { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? PenaltyAmount { get; set; }

        [Column(TypeName = "float")]
        public double? Percentage { get; set; }

        [Column(TypeName = "float")]
        public double? PercentageAll { get; set; }

        [Column(TypeName = "varchar(5)")]
        public string? StatusID { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string? Status { get; set; }

    }
}
