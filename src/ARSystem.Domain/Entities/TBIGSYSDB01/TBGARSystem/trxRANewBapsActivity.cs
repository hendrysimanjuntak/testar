using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRANewBapsActivity", Schema = "dbo")]
    public class trxRANewBapsActivity 
    {
        [Key, Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key, Column(Order = 1)]
        [MaxLength(30)]
        public string SONumber { get; set; }

        [Column(Order = 2)]
        public bool? CheckListDoc { get; set; } = false;

        [Column(Order = 3)]
        public bool? BapsValidation { get; set; } = false;

        [Column(Order = 4)]
        public bool? BapsPrint { get; set; } = false;

        [Column(Order = 5)]
        public bool? BapsInput { get; set; } = false;

        [Key, Column(Order = 6)]
        public int SIRO { get; set; }

        [Key, Column(Order = 7)]
        public int BapsType { get; set; }

        [Key, Column(Order = 8)]
        public int PowerType { get; set; }

        public int? mstRAActivityID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }

        [MaxLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(20)]
        public string UpdatedBy { get; set; }
    }
}
