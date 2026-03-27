using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstArea", Schema = "dbo")]
    public class mstArea
    {
        [Key]
        [StringLength(5)]
        public string AreaID { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string AreaName { get; set; } = null!;

        public bool? IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string CreatedBy { get; set; } = null!;
    }
}
