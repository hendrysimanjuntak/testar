using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwStopAccrueEmail", Schema = "dbo")]
    public class vwStopAccrueEmail
    {
		public int ID { get; set; }

		[Column(TypeName = "varchar(50)")]
		public string? RequestNumber { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }

        [Key]
        [Column(TypeName = "varchar(50)")]
		public string? SONumber { get; set; }

		[Column(TypeName = "varchar(50)")]
		public string? SiteID { get; set; }

		[Column(TypeName = "varchar(255)")]
		public string? SiteName { get; set; }

		[Column(TypeName = "varchar(20)")]
		public string? OperatorID { get; set; }
        public int? StatusID { get; set; }

		[Column(TypeName = "varchar(100)")]
		public string? Status { get; set; }
        public int? SubmissionTypeID { get; set; }

		[Column(TypeName = "varchar(20)")]
		public string? SubmissionType { get; set; }
		[Column(TypeName = "varchar(250)")]
		public string? ApprovalRemarks { get; set; }
    }
}
