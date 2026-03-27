using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwRABulkTransactionReconcilePKPDetail", Schema = "dbo")]
	public class vwRABulkTransactionReconcilePKPDetail
	{
		[Required]
		public long ID { get; set; }

		[Required]
		public long trxHeaderID { get; set; }

		[Required]
		public bool IsValid { get; set; }

		[Required]
		[StringLength(7)]
		public string StatusValid { get; set; }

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
		public DateTime ActivationDate { get; set; }

		[StringLength(4000)]
		public string ActivationDateString { get; set; }

		[Required]
		public DateTime StartLeaseDate { get; set; }

		[StringLength(4000)]
		public string StartLeaseDateString { get; set; }

		[Required]
		public DateTime EndLeaseDate { get; set; }

		[StringLength(4000)]
		public string EndLeaseDateString { get; set; }

		[Required]
		public decimal SharingRevenueAmount { get; set; }

		[Required]
		public DateTime StartInvoiceDate { get; set; }

		[StringLength(4000)]
		public string StartInvoiceDateString { get; set; }

		[Required]
		public DateTime EndInvoiceDate { get; set; }

		[StringLength(4000)]
		public string EndInvoiceDateString { get; set; }

		[Required]
		public int Term { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }
        
    }
}
