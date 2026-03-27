using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;


namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRAFTTHOTCHCXLDetail", Schema = "dbo")]
    public class trxRAFTTHOTCHCXLDetail
    {
        [Key]
        public long ID { get; set; }
        public long HeaderID { get; set; }
        public string SONumber { get; set; }
        public string WOID { get; set; }
        public int Term { get; set; }
        public string HomepassID { get; set; }
        public string ConnectivityStatus { get; set; }
        public int? RegionID { get; set; }
        public string RegionName { get; set; }
        public int? ProvinceID { get; set; }
        public string ProvinceName { get; set; }
        public int? ResidenceID { get; set; }
        public string ResidenceName { get; set; }
        public DateTime? ConnectedDate { get; set; }
        public DateTime? DismantledDate { get; set; }
        public decimal? ConnectedPrice { get; set; }
        public decimal? DismantledPrice { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }
}
