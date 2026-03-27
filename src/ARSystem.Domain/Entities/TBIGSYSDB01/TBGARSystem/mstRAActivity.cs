using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstRAActivity", Schema = "dbo")]
    public class mstRAActivity
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(50)]
        public string ActivityName { get; set; }

        [MaxLength(50)]
        public string ActivityLabel { get; set; }

        [MaxLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [MaxLength(20)]
        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
