using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRADocumentCheckingType", Schema = "dbo")]
    public class trxRADocumentCheckingType
    {
        [Key]
        public long ID { get; set; }

        [Required]
        [StringLength(30)]
        public string SONumber { get; set; } = null!;

        [Required]
        public int DocumentID { get; set; }

        [Required]
        public int mstRAActivityID { get; set; }

        [Required]
        public byte CheckType { get; set; } 

        [Required]
        [StringLength(100)]
        public string CheckTypeName { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string Remark { get; set; } = null!;

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string CreatedBy { get; set; } = null!;
    }
}
