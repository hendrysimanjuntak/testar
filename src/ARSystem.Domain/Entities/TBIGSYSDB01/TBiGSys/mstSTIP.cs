using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    public class mstSTIP
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int STIPID { get; set; }

        [Required]
        [MaxLength(10)]
        public string STIPCode { get; set; }

        [MaxLength(100)]
        public string? STIPDescription { get; set; } 

        public bool? IsActive { get; set; } 

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string CreatedBy { get; set; }
    }
}
