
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

namespace ARSystem.Domain.Models.ViewModels.ReconcilePKP.DataUploadValidation
{
    public class vmDataUploadValidation
    {
        public decimal? ProgressCount { get; set; }
        public int? ModuleID { get; set; }
        public IFormFile? fileExcel { get; set; }

        public bool? isSuccess { get; set; }
        public string? Message { get; set; }
        public int? totalRowExcel { get; set; }
        public string? FilePath { get; set; }

        public DateTime? InvoiceDateMin { get; set; }
        public DateTime? InvoiceDateMax { get; set; }

        public List<vmDataUploadValidationError> ValidationList { get; set; } = new();
        public List<vmDataUploadValidationErrorValue> ValidationValueList { get; set; } = new();
    }
}
