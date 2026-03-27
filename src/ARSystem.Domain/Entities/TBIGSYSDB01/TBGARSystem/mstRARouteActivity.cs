using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstRARouteActivity", Schema = "dbo")]
    public class mstRARouteActivity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public int? MstRARoleActivityID { get; set; }

        [MaxLength(50)]
        public string RouteName { get; set; }

        public int? PrevActivityID { get; set; }

        public int? NextActivityID { get; set; }

        [MaxLength(10)]
        public string Status { get; set; }

        public bool? IsActivity { get; set; }

        [MaxLength(200)]
        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [MaxLength(200)]
        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

    }
}
