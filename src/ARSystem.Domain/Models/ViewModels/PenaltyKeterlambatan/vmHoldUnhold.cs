using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan
{

    public class vmHoldUnhold
    {
        public int ID { get; set; }
        public string? InvNo { get; set; }
        public string? StatusID { get; set; }
        public string? InvNoPayment { get; set; }
        public string? InvPenalty { get; set; }
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public string? Reason { get; set; }
        public string? RequestType { get; set; }
        public IFormFile? Attachment { get; set; }
        public double? PercentagePenaltyToDPP { get; set; }
        public string? ReceiptFromOperator { get; set; }
        public string? AttachmentName { get; set; }
        public decimal? PenaltyAmount { get; set; }


        public string? Action { get; set; }
        public List<vmHoldUnhold> HoldUnholdList { get; set; } = new();
    }
}
