using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGSAPIntegration
{
    [Table("stgTRStatusPenerimaanPembayaran", Schema = "dbo")]
    public class stgTRStatusPenerimaanPembayaran
    {
        [Key]
        public long ID { get; set; }
        public string RekeningKoranId { get; set; } = null!;
        public string? DocumentPayment { get; set; }
        public string? CompanyCode { get; set; }
        public string? TanggalUangMasuk { get; set; }
        public decimal? TotalPayment { get; set; }
        public string? Currency { get; set; }
        public string? NamaBank { get; set; }
        public string? NomorRekening { get; set; }
        public string? Keterangan { get; set; }
        public string? EntryDate { get; set; }
        public string? EntryTime { get; set; }
        public string? MessageType { get; set; }
        public string Message { get; set; } = null!;
        public DateTime? CreatedDate { get; set; }
    }
}
