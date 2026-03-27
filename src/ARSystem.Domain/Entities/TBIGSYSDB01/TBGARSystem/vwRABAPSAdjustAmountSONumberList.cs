using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwRABAPSAdjustAmountSONumberList", Schema = "dbo")]
    public class vwRABAPSAdjustAmountSONumberList
    {
        [Key]
        public long ID { get; set; }
        public long trxRABAPSValidationID { get; set; }
        public string SONumber { get; set; }
        public string ActivityOwner { get; set; }
    }
}
