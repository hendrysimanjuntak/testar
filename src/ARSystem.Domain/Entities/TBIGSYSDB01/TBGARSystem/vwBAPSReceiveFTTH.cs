using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwBAPSReceiveFTTH", Schema = "dbo")]
    public class vwBAPSReceiveFTTH
    {
        [Key]
        public long ID { get; set; }
        public long? HeaderID { get; set; }
        public string? DocumentNumber { get; set; }
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public string? BAPSType { get; set; }
        public int? SourceDataID { get; set; }
        public string? SourceData { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public decimal? Amount { get; set; }
        public int? TotalSONumb { get; set; }
        public bool? IsReceive { get; set; }
        public DateTime? ReceivedDate { get; set; }
    }
}
