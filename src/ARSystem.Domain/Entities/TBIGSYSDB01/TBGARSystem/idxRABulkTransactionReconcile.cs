using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("idxRABulkTransactionReconcile", Schema = "dbo")]
	public class idxRABulkTransactionReconcile : ITenantAwareEntity, IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long ID { get; set; }

		[Required]
		public long trxRABulkTransactionReconcileID { get; set; }

		[Required]
		public int mstRABulkTransactionStatusValidationID { get; set; }

		public int? MstCompanyGroupID { get; set; }
		public int? MstCompanyID { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
