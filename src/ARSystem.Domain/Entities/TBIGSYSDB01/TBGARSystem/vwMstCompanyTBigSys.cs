using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwMstCompanyTBigSys", Schema = "dbo")]
    public class vwMstCompanyTBigSys
    {
        [Key]
        [MaxLength(5)]
        public string CompanyID { get; set; }

        [MaxLength(5)]
        public string? CompanyIDAX { get; set; }

        [Required]
        [MaxLength(100)]
        public string Company { get; set; }

        public bool? IsActive { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string CreatedBy { get; set; }
    }
}
