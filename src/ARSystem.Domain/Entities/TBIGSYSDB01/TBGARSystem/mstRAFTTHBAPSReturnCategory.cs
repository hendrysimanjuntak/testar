using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstRAFTTHBAPSReturnCategory")]
    public class mstRAFTTHBAPSReturnCategory
    {
        [Key]
        public int ID { get; set; }
        public string? Description { get; set; }
        public bool? isDeleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
