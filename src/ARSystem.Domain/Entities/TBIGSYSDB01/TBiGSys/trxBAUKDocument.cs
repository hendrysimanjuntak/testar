using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("trxBAUKDocument", Schema = "dbo")]
    public class trxBAUKDocument
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int TrxBAUKDocumentID { get; set; }

        [Required]
        [MaxLength(50)]
        public string SONumber { get; set; }

        [Required]
        public int BAUKDocumentID { get; set; }
        public DateTime? DocDate { get; set; }

        [Required]
        [MaxLength(300)]
        public string DocNumber { get; set; }
        [Required]
        [MaxLength(50)]
        public string DocStatus { get; set; }
        public bool? CheckedByPMO { get; set; }
        public bool? CheckedByRA { get; set; }
        public string? Remark { get; set; } 
        [MaxLength(500)]
        public string? RemarkRFB { get; set; }
        public string? RemarkPMO { get; set; } 
        [Required]
        public DateTime CreatedDate { get; set; }
        [Required]
        [MaxLength(20)]
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        [MaxLength(20)]
        public string? UpdatedBy { get; set; }
    }
}
