using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("idxTeritory", Schema = "dbo")]
    public class idxTeritory
    {
        [Key]
        public int idxTeritoryID { get; set; }

        public int ResidenceID { get; set; }

        public int ProvinceID { get; set; }

        public int RegionID { get; set; }
    }
}
