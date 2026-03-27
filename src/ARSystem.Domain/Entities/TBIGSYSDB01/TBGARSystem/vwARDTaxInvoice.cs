using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwARDTaxInvoice", Schema = "dbo")]
	public class vwARDTaxInvoice
	{
		[Required]
		public long ID { get; set; }

        public long? taxInvoiceEditID { get; set; }

        [Required]
		public int StatusApprovalID { get; set; }

		[Required]
		[StringLength(50)]
		public string StatusApprovalName { get; set; }

        [Required]
        [StringLength(50)]
        public string RequestNumber { get; set; }
        
        [Required]
		[StringLength(50)]
		public string InvoiceNumber { get; set; }

		[Required]
        [StringLength(50)]
        public string PrevTaxInvoiceNumber { get; set; }

		[Required]
		[StringLength(50)]
		public string TaxInvoiceNumber { get; set; }

		[Required]
		public DateTime TaxInvoiceDate { get; set; }

		[StringLength(4000)]
		public string TaxInvoiceDateString { get; set; }

		public string RequestorName { get; set; }

		[Required]
		[StringLength(100)]
		public string RequestorID { get; set; }

		[Required]
		public DateTime CreatedDate { get; set; }

		public string CreatedDateString { get; set; }

        public string? Remarks { get; set; }

        public int? CompanyGroupID { get; set; }

        public int? CompanyID { get; set; }

        public bool?  IsActive { get; set; }
        public string?  IsActiveString { get; set; }

        public string ModifyBy { get; set; }

        public DateTime? ModifyDate { get; set; }

        public string ModifyDateString { get; set; }
    }
}
