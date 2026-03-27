using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwRABulkTransactionValidationResult", Schema = "dbo")]
	public class vwRABulkTransactionValidationResult
	{
		[Required]
		public long ID { get; set; }

		[Required]
		public int ModuleID { get; set; }

		public long? trxHeaderID { get; set; }

		public long? trxReconcilePKPID { get; set; }

		public int? ExcelRowNumber { get; set; }

		[Required]
		public int ValidationID { get; set; }

		[Required]
		[StringLength(500)]
		public string ValidationDescription { get; set; }

		[StringLength(8000)]
		public string FinalErrorMessage { get; set; }

	}
}
