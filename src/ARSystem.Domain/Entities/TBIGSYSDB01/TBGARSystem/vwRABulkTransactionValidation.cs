using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwRABulkTransactionValidation", Schema = "dbo")]
	public class vwRABulkTransactionValidation
	{
		[Required]
		public int ID { get; set; }

		[Required]
		public int ModuleID { get; set; }

		[Required]
		public int ValidationTypeID { get; set; }

		[StringLength(200)]
		public string ValidationTypeName { get; set; }

		[Required]
		[StringLength(500)]
		public string Description { get; set; }

		[StringLength(500)]
		public string Condition { get; set; }

		[Required]
		[StringLength(500)]
		public string ErrorMessage { get; set; }

		[Required]
		public int Sequence { get; set; }

		[Required]
		public bool IsActive { get; set; }

	}
}
