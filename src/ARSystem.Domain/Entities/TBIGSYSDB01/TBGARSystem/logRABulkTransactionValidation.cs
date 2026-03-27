using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("logRABulkTransactionValidation", Schema = "dbo")]
	public class logRABulkTransactionValidation : IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long ID { get; set; }

		[Required]
		public long trxRABulkTransactionValidationID { get; set; }

		[Required]
		public long trxRABulkTransactionID { get; set; }

		[Required]
		public long trxRABulkTransactionDetailID { get; set; }

		[Required]
		public int mstRABulkTransactionValidationID { get; set; }

		[StringLength(255)]
		public string ErrorValue { get; set; }

		[Required]
		public string ErrorMessageValue { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
