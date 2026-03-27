using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("logRABulkTransactionReconcilePKPValidation", Schema = "dbo")]
	public class logRABulkTransactionReconcilePKPValidation : IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long ID { get; set; }

		public long? trxRABulkTransactionReconcilePKPValidationID { get; set; }

		[Required]
		public long trxRABulkTransactionReconcilePKPID { get; set; }

		[Required]
		public int mstRABulkTransactionValidationID { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
