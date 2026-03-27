using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwRAFTTHRTIDataDetailHomepass", Schema = "dbo")]
    public class vwRAFTTHRTIDataDetailHomepass
    {
        [Key]
        public long Id { get; set; }   
        public string SONumber { get; set; } = null!;
        public int Term { get; set; }  
        public string? HomepassID { get; set; }
        public string RegionName { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? ConnectedDate { get; set; }
        public string? DismantledDate { get; set; }
        public string? ClusterName { get; set; }
    }
}

