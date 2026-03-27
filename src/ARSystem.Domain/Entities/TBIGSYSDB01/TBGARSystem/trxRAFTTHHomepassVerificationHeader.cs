using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;


namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxRAFTTHHomepassVerificationHeader", Schema = "dbo")]
    public class trxRAFTTHHomepassVerificationHeader
    {
        [Key]
        public int ID { get; set; }   
        public string SONumber { get; set; }
        public string HomepassID { get; set; }
        public string WOID { get; set; }
        public string CustomerWOID { get; set; }
        public string ApprovalStatus { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
