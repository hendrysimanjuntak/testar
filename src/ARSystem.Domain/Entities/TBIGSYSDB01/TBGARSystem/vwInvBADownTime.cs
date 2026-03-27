using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwInvBADownTime", Schema = "dbo")]
    public class vwInvBADownTime
    {

        [Key]
        public int ID { get; set; }
        public int InvNo { get; set; }
        public string InvNo2 { get; set; }
        public string OperatorID { get; set; }
        public string CompanyID { get; set; }
    }
}
