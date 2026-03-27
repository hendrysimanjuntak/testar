using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("mstRABulkTransactionValidation", Schema = "dbo")]
	public class mstRABulkTransactionValidation : IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }

		[Required]
		public int mstRABulkTransactionModuleID { get; set; }

		[Required]
		public int mstRABulkTransactionDynamicColumnID { get; set; }

		public int? mstRABulkTransactionDynamicColumnID_Compare { get; set; }

		[Required]
		[StringLength(50)]
		public string ValidationType { get; set; }

		[Required]
		[StringLength(50)]
		public string DataType { get; set; }

		[Required]
		public string ErrorMessage { get; set; }

		[Required]
		public int Sequence { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
