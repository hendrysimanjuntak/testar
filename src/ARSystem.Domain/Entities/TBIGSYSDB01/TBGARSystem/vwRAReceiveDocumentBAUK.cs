using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwRAReceiveDocumentBAUK", Schema = "dbo")]
    public class vwRAReceiveDocumentBAUK
    {
        [Key]
        [MaxLength(50)]
        public string SONumber { get; set; }

        [Key, Column(Order = 1)]
        [MaxLength(50)]
        public string StatusDoc { get; set; }

        [MaxLength(255)]
        public string PICReceive { get; set; }

        public DateTime? ReceiveDate { get; set; }

        [MaxLength(150)]
        public string Remarks { get; set; }
    }
}
