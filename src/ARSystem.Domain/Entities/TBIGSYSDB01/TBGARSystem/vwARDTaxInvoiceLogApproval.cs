using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwARDTaxInvoiceLogApproval", Schema = "dbo")]
	public class vwARDTaxInvoiceLogApproval
	{
		[Required]
		public long ID { get; set; }

        public long? TaxInvoiceID { get; set; }

        public long? TaxInvoiceEditID { get; set; }

		[Required]
		[StringLength(50)]
		public string RequestNumber { get; set; }

		public int? StatusApprovalID { get; set; }

		[StringLength(100)]
		public string StatusApprovalName { get; set; }

		[Required]
		[StringLength(50)]
		public string Decision { get; set; }

		[Required]
		[StringLength(255)]
		public string Remarks { get; set; }

		[Required]
		[StringLength(50)]
		public string ActionBy { get; set; }

		public string ActionByName { get; set; }

		[Required]
		public DateTime ActionDate { get; set; }

		[StringLength(4000)]
		public string ActionDateString { get; set; }

	}
}
