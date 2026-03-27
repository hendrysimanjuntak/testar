using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan
{
    public class vmHoldUnholdPreview
    {
        public long ID { get; set; }
        public string? SONumber { get; set; }
        public string? InvNo { get; set; }
        public string? InvPenalty { get; set; }
        public string? Status { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public string? ErrorMessage { get; set; }
        public string? WarningMessage { get; set; }
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public string? StatusID { get; set; }
        public decimal? DPPAmount { get; set; }
        public double? PercentagePenaltyToDPP { get; set; }
        public string? Reason { get; set; }



    }
}
