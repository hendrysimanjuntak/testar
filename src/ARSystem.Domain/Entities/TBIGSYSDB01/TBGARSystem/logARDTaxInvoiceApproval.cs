using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("logARDTaxInvoiceApproval", Schema = "dbo")]
	public class logARDTaxInvoiceApproval : IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long ID { get; set; }

		[Required]
		public long trxARDTaxInvoiceID { get; set; }

		public long? trxARDTaxInvoiceEditID { get; set; }

		[Required]
		[StringLength(50)]
		public string RequestNumber { get; set; }

		[Required]
		public int mstARDTaxInvoiceStatusID { get; set; }

		[Required]
		[StringLength(50)]
		public string Decision { get; set; }

		[Required]
		[StringLength(255)]
		public string Remarks { get; set; }

		[Required]
		[StringLength(50)]
		public string ActionBy { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
