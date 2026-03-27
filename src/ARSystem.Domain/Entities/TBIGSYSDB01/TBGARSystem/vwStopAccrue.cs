using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwStopAccrue", Schema = "dbo")]
    public class vwStopAccrue : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string RequestNumber { get; set; }

        public string InitiatiorID { get; set; }

        public string InitiatorName { get; set; }
        public string DepartementCode { get; set; }
        public string? ActivityOwnerID { get; set; }

        public string? ActivityOwner { get; set; }

        [Required]
        public int SubmissionTypeID { get; set; }

        public string SubmissionType { get; set; }

        [Required]
        public int StatusID { get; set; }

        public string Status { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartEffectiveDate { get; set; }
        public string? FilePath { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndEffectiveDate { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int RemainingLT { get; set; }
        public int RemainingApproval { get; set; }
    }
}
