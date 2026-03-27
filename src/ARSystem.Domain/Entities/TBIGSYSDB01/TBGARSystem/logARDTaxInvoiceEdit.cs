using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("logARDTaxInvoiceEdit", Schema = "dbo")]
	public class logARDTaxInvoiceEdit : ITenantAwareEntity, IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long ID { get; set; }

		[Required]
		public long trxARDTaxInvoiceEditID { get; set; }

		[Required]
		public int mstARDTaxInvoiceStatusID { get; set; }

		[Required]
		public long trxARDTaxInvoiceID { get; set; }

        [Required]
        public string RequestNumber { get; set; }

        [Required]
		public DateTime EditRequestDate { get; set; }

		[Required]
		[StringLength(100)]
		public string EditRequestor { get; set; }

		[Required]
		[StringLength(50)]
		public string InvoiceNumber { get; set; }

		[Required]
		[StringLength(50)]
		public string TaxInvoiceNumber { get; set; }

		[Required]
		public DateTime TaxInvoiceDate { get; set; }

		[Required]
		public string Remarks { get; set; }

		public int? MstCompanyGroupID { get; set; }
		public int? MstCompanyID { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
