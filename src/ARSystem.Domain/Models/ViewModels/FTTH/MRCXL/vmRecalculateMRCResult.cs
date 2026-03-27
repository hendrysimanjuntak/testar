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
    public class vmRecalculateMRCResult
    {
        public string SONumber { get; set; } = null!;
        public string DGName { get; set; } = null!;
        public int Term { get; set; }

        public int TotalConnect { get; set; }
        public int TotalRevoke { get; set; }

        public decimal Tier1UpperLimit { get; set; }
        public decimal Tier1BasePrice { get; set; }
        public decimal Tier1Multiplier { get; set; }
        public decimal Tier1Amount { get; set; }

        public decimal Tier2BasePrice { get; set; }
        public decimal Tier2Multiplier { get; set; }
        public decimal Tier2Amount { get; set; }

        public decimal TotalAmount => Tier1Amount + Tier2Amount;

    }
}
