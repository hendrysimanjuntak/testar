using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwARActivityStatusList", Schema = "dbo")]
    public class vwARActivityStatusList
    {
        [Key]
        public int? ModuleID { get; set; }
        public string? ModuleName { get; set; }
        public int? CurrentActivityID { get; set; }
        public string? CurrentActivityName { get; set; }
        public int? ActivityStatusID { get; set; }
        public string? StatusName { get; set; }
    }
}
