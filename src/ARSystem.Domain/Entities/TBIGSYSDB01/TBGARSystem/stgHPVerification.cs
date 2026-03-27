using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;


namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("stgHPVerification", Schema = "dbo")]
    public class stgHPVerification
    {
        [Key]
        public int StgID { get; set; }
        public int? DiffCounter { get; set; }

        [StringLength(20)]
        public string? Customer { get; set; }

        [StringLength(20)]
        public string? SONumber { get; set; }

        [StringLength(100)]
        public string? HomepassID { get; set; }

        public int? ID { get; set; }

        public int? HPVerificationID { get; set; }

        [StringLength(25)]
        public string? ApprovalStatus { get; set; }

        public int? DeploymentBatch { get; set; }

        [StringLength(50)]
        public string? CustomerWOID { get; set; }

        public DateTime? InstallationDate { get; set; }

        public int? InstallationStatusID { get; set; }

        [StringLength(200)]
        public string? InstallationStatus { get; set; }

        public DateTime? StartLeaseDate { get; set; }

        public DateTime? EndLeaseDate { get; set; }

        [StringLength(50)]
        public string? STIPNumber { get; set; }

        [StringLength(50)]
        public string? WOID { get; set; }

        public DateTime? WOCompleteDate { get; set; }

        public int? WOTypeID { get; set; }

        [StringLength(255)]
        public string? WOType { get; set; }

        public int? WOStatusID { get; set; }

        [StringLength(200)]
        public string? WOStatus { get; set; }
    }
}
