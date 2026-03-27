using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRALogActivity", Schema = "dbo")]
    public class trxRALogActivity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [MaxLength(20)]
        public string UserID { get; set; }

        public int? mstRAActivityID { get; set; }

        public long? TransactionID { get; set; }

        [MaxLength(255)]
        public string Remarks { get; set; }

        [MaxLength(50)]
        public string Label { get; set; }

        [MaxLength(40)]
        public string SONumber { get; set; }

        public bool? LogState { get; set; }

        public DateTime? LogDate { get; set; }
    }
}
