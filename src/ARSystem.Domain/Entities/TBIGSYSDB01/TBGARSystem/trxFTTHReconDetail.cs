using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHReconDetail", Schema = "dbo")]
    public class trxFTTHReconDetail : IAuditableEntity
    {
        [Key]
        public long ID { get; set; }
        public long HeaderID { get; set; }
        public string? DocumentNumber { get; set; }
        public string? SONumber { get; set; }
        public string? WOID { get; set; }
        public string? SiteIDCustomer { get; set; }
        public string? SiteNameCustomer { get; set; }
        public int? Siro { get; set; }
        public int? RegionalID { get; set; }
        public string? RegionalName { get; set; }
        public int? ProvinceID { get; set; }
        public string? ProvinceName { get; set; }
        public int? CityID { get; set; }
        public string? CityName { get; set; }
        public int? Term { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? BaseLeaseDate { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? InflationAmount { get; set; }
        public decimal? AdditionalAmount { get; set; }
        public decimal? Amount { get; set; }
        public string? ValidationStatus { get; set; }
        public string? ValidationMessage { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsActive { get; set; }
    }
}