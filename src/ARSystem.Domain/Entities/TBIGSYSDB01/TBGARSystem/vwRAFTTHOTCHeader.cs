using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwRAFTTHOTCHeader", Schema = "dbo")]
    public class vwRAFTTHOTCHeader
    {
        [Key]
        public long ID { get; set; }
        public string? PONumber { get; set; }
        public DateTime? PODate { get; set; }
        public int? StatusID { get; set; }    
        public string? StatusDescription { get; set; }
        public string? CustomerID { get; set; }
        public string? CompanyID { get; set; }
        public string? CompanyName { get; set; }
        public int TotalHomepass { get; set; }
        public int TotalConnected { get; set; }
        public int TotalDismantled { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public decimal? TotalConnectedPrice { get; set; }
        public decimal? TotalDismantledPrice { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? POFileName { get; set; }
        public string? POFilePath { get; set; }
        public string? HPFileName { get; set; }
        public string? HPFilePath { get; set; }
        public string? UploadRemark { get; set; }
        public int? ReturnCategoryID { get; set; }       
        public string? ReturnCategory { get; set; }
        public string? ReturnRemark { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}