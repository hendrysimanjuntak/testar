using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwRABulkTransactionValidationColumn", Schema = "dbo")]
	public class vwRABulkTransactionValidationColumn
	{
		[Required]
		public int ID { get; set; }

        public int ModuleID { get; set; }
         
        [Required]
		public int ValidationID { get; set; }

		[StringLength(500)]
		public string ValidationDescription { get; set; }

		public int? ValidationTypeID { get; set; }

		[StringLength(200)]
		public string ValidationTypeName { get; set; }

		public int? ColumnID { get; set; }

		[StringLength(225)]
		public string ColumnName { get; set; }

		[StringLength(225)]
		public string ColumnDisplayName { get; set; }

		public int? DataTypeID { get; set; }

		[StringLength(255)]
		public string DataTypeName { get; set; }
	}
}
