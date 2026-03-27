using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.RevenueAssurance.Reconcile.DataUploadValidation
{
    public class ExcelProgressDto
    {
        public int? TotalMasterColumn { get; set; }
        public int? FilledColumn { get; set; }
        public decimal? Percentage { get; set; }

        public List<string>? FilledColumns { get; set; } = new();
        public List<string>? EmptyColumns { get; set; } = new();
        public List<string>? MissingColumns { get; set; } = new();
    }
}
