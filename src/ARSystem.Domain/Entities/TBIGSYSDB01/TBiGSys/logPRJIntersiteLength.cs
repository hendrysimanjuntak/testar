using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("logPRJIntersiteLength", Schema = "dbo")]
    public class logPRJIntersiteLength
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(20)]
        public string SONumber { get; set; } = null!;

        [Required]
        public int LengthTypeID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Length { get; set; } 

        [StringLength(255)]
        public string? Remark { get; set; } 

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string CreatedBy { get; set; } = null!;
    }
}
