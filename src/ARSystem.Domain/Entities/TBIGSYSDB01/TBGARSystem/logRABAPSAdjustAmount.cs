using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("logRABAPSAdjustAmount", Schema = "dbo")]
    public class logRABAPSAdjustAmount
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        [Required]
        public int trxRABAPSAdjustAmountID { get; set; }
        public int? mstBAPSID { get; set; }

        public long? trxReconcileID { get; set; }

        [Required]
        [StringLength(20)]
        public string? SONumber { get; set; }

        [Required]
        public int BAPSTypeID { get; set; }

        public int SIRO { get; set; }

        [Required]
        public DateTime StartDateInvoice { get; set; }

        [Required]
        [Column(TypeName = "numeric(21,2)")]
        public decimal InvoiceAmountCustom { get; set; }

        [Required]
        [Column(TypeName = "numeric(21,2)")]
        public decimal InvoiceAmountCalculation { get; set; }

        public string? ActivityOwner { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [StringLength(20)]
        public string? ApprovedBy { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
