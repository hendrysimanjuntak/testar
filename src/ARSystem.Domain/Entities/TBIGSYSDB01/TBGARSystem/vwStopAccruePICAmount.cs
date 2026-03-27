using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwStopAccruePICAmount", Schema = "dbo")]
    public class vwStopAccruePICAmount
    {
        [Key]
        public int TrxStopAccrueID { get; set; }
        public string? PICDivision { get; set; }
        public string? Directorate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
