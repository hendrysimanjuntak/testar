using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwChecklistInvoice", Schema = "dbo")]
    public class vwChecklistInvoice
    {
        [Key]
        public long ID { get; set; }
        public string? InvoiceNumber { get; set; }

        public string? InvoiceTemp { get; set; }

        public string? CompanyInvoiceID { get; set; }

        public string CompanyInvoice { get; set; } = null!;

        public string? CustomerInvoiceID { get; set; }

        public string CustomerInvoice { get; set; } = null!;

        public int? mstInvoiceTermTypeID { get; set; }

        public string? InvoiceTermType { get; set; }

        public string? TaxNumber { get; set; }

        public decimal? DPPAmount { get; set; }

        public decimal? PPNAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? DiscountAmount { get; set; }

        public decimal? PenaltyAmount { get; set; }

        public string? PostedBy { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public DateTime? ChecklistByARData { get; set; }

        public DateTime? ChecklistByARCollection { get; set; }


        public DateTime? PostingDate { get; set; }

        public string? Remarks { get; set; }

        public string? InvoiceNonRevenue { get; set; }
        public int? mstARActivityStatusID { get; set; }

        public string? VerificationStatus { get; set; }

        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; } = null!;

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
