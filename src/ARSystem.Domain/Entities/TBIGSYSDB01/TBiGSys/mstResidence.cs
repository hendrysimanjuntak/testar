using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstResidence", Schema = "dbo")]
    public class mstResidence
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ResidenceID { get; set; }

        [Required]
        [StringLength(100)]
        public string ResidenceName { get; set; }

        public int? ResidenceIDLegacy { get; set; }

        public int? ProvinceIDLegacy { get; set; }

        [StringLength(10)]
        public string? ResidenceCode { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string CreatedBy { get; set; }
    }
}
