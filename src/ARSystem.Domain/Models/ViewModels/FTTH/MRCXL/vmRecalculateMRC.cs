using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.FTTH.MRCXL
{
    public class vmRecalculateMRC
    {
        public long Id { get; set; }                 
        public string SONumber { get; set; } = null!;
        public int Term { get; set; }
        public string DGName { get; set; } = null!;
        public decimal TotalConnected { get; set; }
        public decimal TotalRevoke { get; set; }

    }
}
