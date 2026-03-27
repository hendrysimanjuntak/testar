using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    public class trxBAUKOperator
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrxBAUKOperatorID { get; set; }

        [Required]
        [StringLength(50)]
        public string SONumber { get; set; } = string.Empty;

        [StringLength(50)]
        public string? BAUKNumber { get; set; }

        public DateTime? BAUKDate { get; set; }

        public DateTime? BAUKDone { get; set; }

        public DateTime? DocumentReceiveDate { get; set; }

        [StringLength(50)]
        public string? BAUFNumber { get; set; }

        public DateTime? BAUFDate { get; set; }

        public DateTime? BAUFDone { get; set; }

        public DateTime? ATPCustomerDone { get; set; }

        public int? BAUKDetailPICAID { get; set; }

        public bool? IsRejectedByRA { get; set; }

        public string? RemarkRejectedByRA { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string CreatedBy { get; set; } = string.Empty;

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }
    }
}
