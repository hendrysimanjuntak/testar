using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Domain.Models.ViewModels.StopAccrue
{
    public class vmMasterSOW
    {
        public int RealId { get; set; }
        public int id { get; set; }
        public string? tenantType { get; set; } = null!;
        public string? tenantTypeCategory { get; set; } = null!;
        public string? chief { get; set; } = null!;
    }
}
