using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("logRABulkTransactionReconcilePKP", Schema = "dbo")]
	public class logRABulkTransactionReconcilePKP : IAuditableEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long ID { get; set; }

		[Required]
		public long trxRABulkTransactionReconcilePKPID { get; set; }

		[Required]
		public long trxRABulkTransactionID { get; set; }

        public int mstRABulkTransactionRowStatusProcessID { get; set; }
        
        [Required]
        public int ExcelRowNumber { get; set; }
        
        [Required]
		[StringLength(50)]
		public string CustomerID { get; set; }

		[Required]
		[StringLength(255)]
		public string CustomerName { get; set; }

		[Required]
		[StringLength(50)]
		public string SalesCode { get; set; }

		[Required]
		[StringLength(50)]
		public string SNONT { get; set; }

		[Required]
		[StringLength(50)]
		public string FAT { get; set; }

		[Required]
		[StringLength(255)]
		public string Installer { get; set; }

		[Required]
		[StringLength(255)]
		public string Company { get; set; }

		[Required]
		public decimal IKRAmount { get; set; }

		[Required]
		public decimal SharingRevenueAmount { get; set; }

		[Required]
		public DateTime ActivationDate { get; set; }

		[Required]
		public DateTime StartLeaseDate { get; set; }

		[Required]
		public DateTime EndLeaseDate { get; set; }

		[Required]
		public DateTime StartInvoiceDate { get; set; }

		[Required]
		public DateTime EndInvoiceDate { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        public int Term { get; set; }

        [Required]
		public bool IsValid { get; set; }

        public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public bool? IsActive { get; set; }

	}
}
