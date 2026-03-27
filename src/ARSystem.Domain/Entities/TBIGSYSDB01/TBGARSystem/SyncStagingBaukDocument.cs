using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("SyncStagingBaukDocument", Schema = "dbo")]
    public class SyncStagingBaukDocument
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [MaxLength(50)]
        public string SONumber { get; set; }

        [MaxLength(1)]
        public string DocStatus { get; set; }

        [MaxLength(1)]
        public string CheckedBaps { get; set; }

        [MaxLength(20)]
        public string StsDoc { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [MaxLength(50)]
        public string ModifiedBy { get; set; }
    }
}
