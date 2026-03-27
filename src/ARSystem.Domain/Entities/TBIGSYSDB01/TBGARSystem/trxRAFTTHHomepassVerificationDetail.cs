using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;


namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRAFTTHHomepassVerificationDetail", Schema = "dbo")]
    public class trxRAFTTHHomepassVerificationDetail
    {
        [Key]
        public int ID { get; set; }
        public int HeaderID { get; set; }
        public string? SONumber { get; set; }
        public int No { get; set; }
        public string? Document { get; set; }
        public string? DocumentSource { get; set; }
        public string? DocumentPath { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
