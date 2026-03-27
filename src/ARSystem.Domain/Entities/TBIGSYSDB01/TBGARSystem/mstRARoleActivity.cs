using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstRARoleActivity", Schema = "dbo")]
    public class mstRARoleActivity
    {
        [Key]
        public int ID { get; set; }
        [StringLength(50)]
        public string RoleName { get; set; }

    }
}
