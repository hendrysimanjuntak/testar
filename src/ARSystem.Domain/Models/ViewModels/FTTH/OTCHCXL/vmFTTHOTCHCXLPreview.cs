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

namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL
{
    public class vmFTTHOTCHXCLPreview
    {
        public long ID { get; set; }
        public string HomepassID { get; set; }
        public string WOID { get; set; }
        public string SONumber { get; set; }
        public string ConnectivityStatus { get; set; }

        public string ResidenceName { get; set; }
        public string ProvinceName { get; set; }
        public string RegionName { get; set; }

        public DateTime? ConnectedDate { get; set; }
        public DateTime? DismantledDate { get; set; }

        public decimal? ConnectedPrice { get; set; }
        public decimal? DismantledPrice { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }

        public string? RemarkMessage { get; set; }
        public bool IsValid => string.IsNullOrEmpty(RemarkMessage);

    }
}
