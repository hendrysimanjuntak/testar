using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("trxATP", Schema = "dbo")]
    public class trxATP
    {
        [Key]
        public int trxATPID { get; set; } 

        [Required]
        [StringLength(20)]
        public string SONumber { get; set; } = null!;

        public DateTime? ATPPlanDate { get; set; }
        public DateTime? ATPConfirmDate { get; set; }
        public DateTime? ATPDate { get; set; }
        public DateTime? ATPDone { get; set; }

        [StringLength(100)]
        public string? VendorProjectManager { get; set; }

        [StringLength(20)]
        public string? FieldControllerID { get; set; }

        [StringLength(100)]
        public string? BAUTNumber { get; set; }

        [StringLength(100)]
        public string? VendorName { get; set; }

        [StringLength(50)]
        public string? ContractNumber { get; set; }
        public DateTime? ContractDate { get; set; }

        [StringLength(100)]
        public string? PONumber { get; set; }
        public DateTime? PODate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Distance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PhysicalLength { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CableLength { get; set; }

        public string? Remark { get; set; } 

        [StringLength(500)]
        public string? ApprovalRemark { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string CreatedBy { get; set; } = null!;

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }

        public bool? IsPunchlist { get; set; }

        [StringLength(100)]
        public string? BASONumber { get; set; }

        [StringLength(250)]
        public string? PICProjectRemark { get; set; }

        [StringLength(250)]
        public string? LogisticRemark { get; set; }

        [StringLength(5000)]
        public string? PICAssetRemark { get; set; }

        public DateTime? SubmittedTBIGMobileDate { get; set; }
    }
}
