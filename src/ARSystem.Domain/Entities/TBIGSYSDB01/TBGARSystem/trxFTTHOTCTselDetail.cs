using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHOTCTselDetail", Schema = "dbo")]
    public class trxFTTHOTCTselDetail
    {
        [Key]
        public long ID { get; set; }

        public long HeaderID { get; set; }

        public string SONumber { get; set; }

        public string CompanyInvoice { get; set; }

        public string SiteIDCustomer { get; set; }

        public string SiteNameCustomer { get; set; }

        public string Siro { get; set; }

        public int? Term { get; set; }

        public string DocumentNumber { get; set; }

        public DateTime StartInvoiceDate { get; set; }

        public DateTime EndInvoiceDate { get; set; }

        public DateTime? StartLeaseDate { get; set; }

        public DateTime? EndLeaseDate { get; set; }

        public decimal? BaseLeasePrice { get; set; }

        public decimal? SalesFee { get; set; }

        public decimal? MarketingFee { get; set; }

        public decimal? ManagementFee { get; set; }

        public decimal? DeductionAmount { get; set; }

        public decimal? PenaltyAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }
    }
}
