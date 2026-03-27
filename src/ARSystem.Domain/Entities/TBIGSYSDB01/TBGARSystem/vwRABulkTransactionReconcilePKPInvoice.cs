using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
	[Table("vwRABulkTransactionReconcilePKPInvoice", Schema = "dbo")]
	public class vwRABulkTransactionReconcilePKPInvoice
	{
		[Required]
		public long ID { get; set; }

		[Required]
		public long BTReconcilePKPID { get; set; }

        public string CustomerID { get; set; }

        public int Term { get; set; }
        
        public DateTime StartInvoiceDate { get; set; }

		public DateTime EndInvoiceDate { get; set; }

		public bool? IsValidDone { get; set; }

	}
}
