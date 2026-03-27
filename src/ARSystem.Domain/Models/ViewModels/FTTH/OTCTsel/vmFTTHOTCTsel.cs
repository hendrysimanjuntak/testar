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

namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel
{
    public class vmFTTHOTCTSel
    {
        public string RequestNumber { get; set; }
        public string Status { get; set; }
        public DateTime? SubmittedStartDate { get; set; }
        public DateTime? SubmittedEndDate { get; set; }

        public List<Item> Items { get; set; } = new();

        public class Item
        {
            public string SONumber { get; set; }
            public string CompanyInvoice { get; set; }

            public string SiteIDCustomer { get; set; }
            public string SiteNameCustomer { get; set; }

            public string Siro { get; set; }
            public int? Term { get; set; }

            public string DocumentNumber { get; set; }

            public string StartInvoiceDateRaw { get; set; }
            public string EndInvoiceDateRaw { get; set; }

            public string StartLeaseDateRaw { get; set; }
            public string EndLeaseDateRaw { get; set; }

            public string BaseLeasePriceRaw { get; set; }
            public string SalesFeeRaw { get; set; }
            public string MarketingFeeRaw { get; set; }
            public string ManagementFeeRaw { get; set; }
            public string DeductionAmountRaw { get; set; }
            public string PenaltyAmountRaw { get; set; }
            public string TotalAmountRaw { get; set; }

            public string Status { get; set; }
            public string RequestNumber { get; set; }
            public int TotalSONumber { get; set; }

            public DateTime? SubmittedDate { get; set; }
            public string SubmittedBy { get; set; }
        }
    }

}
