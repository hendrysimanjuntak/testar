using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("mstARDTaxInvoiceColumnExcel", Schema = "dbo")]
	public class mstARDTaxInvoiceColumnExcel : IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }

		[Required]
		[StringLength(100)]
		public string ColumnName { get; set; }

		[Required]
		[StringLength(150)]
		public string DisplayName { get; set; }

		[Required]
		[StringLength(50)]
		public string DataType { get; set; }

		[Required]
		public int SortOrder { get; set; }

		[Required]
		public bool IsRequired { get; set; }

		[Required]
		public bool IsDisplay { get; set; }

		[Required]
		public bool IsUpload { get; set; }

		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
