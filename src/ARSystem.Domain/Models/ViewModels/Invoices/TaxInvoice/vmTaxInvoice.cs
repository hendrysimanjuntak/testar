
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice
{
    public class vmTaxInvoice
    {
        public decimal? ProgressCount { get; set; }
        public IFormFile? fileExcel { get; set; }

        public bool? isSuccess { get; set; }
        public string? Message { get; set; }
        public int? totalRowExcel { get; set; }

        public string?  FilePath { get; set; }
    }
}
