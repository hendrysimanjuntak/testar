using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("logRABulkTransactionReconcilePKPValidationValue", Schema = "dbo")]
	public class logRABulkTransactionReconcilePKPValidationValue : IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }

		public long? trxRABulkTransactionReconcilePKPValidationValueID { get; set; }

		[Required]
		public long trxRABulkTransactionReconcilePKPValidationID { get; set; }

		[Required]
		public int mstRABulkTransactionValidationColumnID { get; set; }

		[Required]
		[StringLength(500)]
		public string ErrorValue { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
