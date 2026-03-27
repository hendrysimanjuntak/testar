using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwRANextActivity", Schema = "dbo")]
    public class vwRANextActivity
    {
        [Key]
        [MaxLength(10)]
        public string CustomerID { get; set; }

        [MaxLength(10)]
        public string Status { get; set; }

        public int? NextActivityID { get; set; }

        [MaxLength(50)]
        public string RouteName { get; set; }

        public int? PrevActivityID { get; set; }

        [MaxLength(50)]
        public string ActivityName { get; set; }

        [MaxLength(50)]
        public string ActivityLabel { get; set; }

        [MaxLength(50)]
        public string RoleName { get; set; }
    }
}
