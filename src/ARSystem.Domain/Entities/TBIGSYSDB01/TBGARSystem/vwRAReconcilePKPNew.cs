using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwRAReconcilePKPNew", Schema = "dbo")]
	public class vwRAReconcilePKPNew
	{
		[Required]
		public long ID { get; set; }

		[Required]
		public long trxRABulkTransactionID { get; set; }

		[Required]
		[StringLength(50)]
		public string ReconcileNumber { get; set; }

		[Required]
		public DateTime ProcessValidDate { get; set; }

		public long? ReconcilePKPCustomerID { get; set; }

		[StringLength(100)]
		public string CustomerID { get; set; }

		[StringLength(255)]
		public string CustomerName { get; set; }

		[StringLength(100)]
		public string SalesCode { get; set; }

		[StringLength(100)]
		public string SNONT { get; set; }

		[StringLength(100)]
		public string FAT { get; set; }

		[StringLength(200)]
		public string Installer { get; set; }

		[StringLength(255)]
		public string Company { get; set; }

		public int? Term { get; set; }

		public long? ReconcilePKPInvoiceID { get; set; }

		public decimal? IKRAmount { get; set; }

		public decimal? SharingRevenueAmount { get; set; }

		public decimal? TotalAmount { get; set; }

		public DateTime? ActivationDate { get; set; }

		public DateTime? StartLeaseDate { get; set; }

		public DateTime? EndLeaseDate { get; set; }

		public DateTime? StartInvoiceDate { get; set; }

		public DateTime? EndInvoiceDate { get; set; }

		[StringLength(4000)]
		public string ActivationDateString { get; set; }

		[StringLength(4000)]
		public string StartLeaseDateString { get; set; }

		[StringLength(4000)]
		public string EndLeaseDateString { get; set; }

		[StringLength(4000)]
		public string StartInvoiceDateString { get; set; }

		[StringLength(4000)]
		public string EndInvoiceDateString { get; set; }

		[Required]
		[StringLength(50)]
		public string ModifyBy { get; set; }

		[Required]
		public DateTime ModifyDate { get; set; }

	}
}
