using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwRABulkTransaction", Schema = "dbo")]
	public class vwRABulkTransaction
	{
		[Required]
		public long ID { get; set; }

		[StringLength(50)]
		public string RequestNumber { get; set; }

		[Required]
		public DateTime RequestDate { get; set; }

		[StringLength(4000)]
		public string RequestDateString { get; set; }

		[Required]
		[StringLength(100)]
		public string RequestorID { get; set; }

		public string RequestorName { get; set; }

		[StringLength(50)]
		public string DepartmentCode { get; set; }

		[StringLength(100)]
		public string DepartmentName { get; set; }

		public int? StatusProcessID { get; set; }

		[StringLength(255)]
		public string StatusProcessName { get; set; }

		public int? ModuleID { get; set; }

		[StringLength(225)]
		public string ModuleName { get; set; }

		public int? TotalData { get; set; }

		public int? TotalFailed { get; set; }

		[Required]
		public bool IsActive { get; set; }

		[Required]
		[StringLength(3)]
		public string IsActiveString { get; set; }

		[Required]
		[StringLength(50)]
		public string CreatedBy { get; set; }

		[Required]
		public DateTime CreatedDate { get; set; }

        public string LastDuration { get; set; }

    }
}
