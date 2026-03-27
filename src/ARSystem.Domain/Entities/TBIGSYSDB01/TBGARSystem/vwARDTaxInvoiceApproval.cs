using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwARDTaxInvoiceApproval", Schema = "dbo")]
	public class vwARDTaxInvoiceApproval
	{
		[Required]
		public long ID { get; set; }

		[Required]
		public long taxInvoiceID { get; set; }

		[Required]
		[StringLength(50)]
		public string RequestNumber { get; set; }

		[Required]
		[StringLength(50)]
		public string InvoiceNumber { get; set; }

		[StringLength(50)]
		public string TaxInvoiceNumber { get; set; }

		[Required]
		[StringLength(50)]
		public string TaxInvoiceNumberNew { get; set; }

		[Required]
		public DateTime TaxInvoiceDate { get; set; }

		[StringLength(4000)]
		public string TaxInvoiceDateString { get; set; }

		[Required]
		public string Remarks { get; set; }

		public string RequestorName { get; set; }

		[Required]
		[StringLength(50)]
		public string RequestorID { get; set; }

		public int? StatusApprovalID { get; set; }

		[StringLength(100)]
		public string StatusApprovalName { get; set; }

		public DateTime? CreatedDate { get; set; }

		public string CreatedDateString { get; set; }

        public string ModifyBy { get; set; }

        public DateTime? ModifyDate { get; set; }

        public string ModifyDateString { get; set; }
    }
}
