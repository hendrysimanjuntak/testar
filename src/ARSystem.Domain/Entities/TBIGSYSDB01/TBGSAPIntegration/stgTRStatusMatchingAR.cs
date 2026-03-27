using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGSAPIntegration
{
    [Table("stgTRStatusMatchingAR", Schema = "dbo")]
    public class stgTRStatusMatchingAR
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [Required]
        [MaxLength(25)]
        public string SourceSys { get; set; }

        [Required]
        [MaxLength(25)]
        public string DocheaderText { get; set; }

        [Required]
        [MaxLength(10)]
        public string Entrydate { get; set; }

        [Required]
        [MaxLength(10)]
        public string Entrytime { get; set; }

        [Required]
        [MaxLength(4)]
        public string CompanycodeInvoice { get; set; }

        [Required]
        [MaxLength(10)]
        public string CustomerNumber { get; set; }

        [Required]
        [MaxLength(4)]
        public string CompanycodePayment { get; set; }

        [Required]
        [MaxLength(10)]
        public string DocumentPayment { get; set; }

        [Required]
        [MaxLength(10)]
        public string Tanggaluangmasuk { get; set; }

        [Required]
        [MaxLength(5)]
        public string Currency { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal TotalPayment { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal NilaiInvoice { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal PaidAmount { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal PphAmount { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal Rounding { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal Wapu { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal Rtgs { get; set; }

        [Column(TypeName = "decimal(23,3)")]
        public decimal Penalty { get; set; }

        [Required]
        [MaxLength(1)]
        public string PpnExpired { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }

        public int? ExecutionStatus { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public int? ResponseCode { get; set; }

        [MaxLength(255)]
        public string? ResponseMessage { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [Required]
        [MaxLength(1)]
        public string FlagOthers { get; set; }

        [MaxLength(10)]
        public string? DocumentNumber { get; set; }

        public int? FiscalYear { get; set; }
    }
}
