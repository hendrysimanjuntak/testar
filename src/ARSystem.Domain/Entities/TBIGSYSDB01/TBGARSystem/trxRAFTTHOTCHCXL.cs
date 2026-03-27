using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;


namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRAFTTHOTCHCXL", Schema = "dbo")]
    public class trxRAFTTHOTCHCXL
    {
        [Key]
        public long ID { get; set; }
        public string? PONumber { get; set; }
        public int? mstRAFTTHStatusID { get; set; }
        public DateTime? PODate { get; set; }
        public string? CustomerID { get; set; }
        public string? CompanyID { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public int? TotalHomepass { get; set; }
        public int? TotalConnected { get; set; }
        public int? TotalDismantled { get; set; }
        public decimal? TotalConnectedPrice { get; set; }
        public decimal? TotalDismantledPrice { get; set; }
        public decimal? TotalAmountPrevious { get; set; }
        public decimal? TotalAmountCurrent { get; set; }
        public string? POFileName { get; set; }
        public string? POFilePath { get; set; }
        public string? HPFileName { get; set; }
        public string? HPFilePath { get; set; }
        public int? mstRAFTTHBAPSReturnCategoryID { get; set; }
        public string? ReturnRemark { get; set; }
        public string? UploadRemark { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
