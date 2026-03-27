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
    [Table("vwFormulaPenalty", Schema = "dbo")]
    public class vwFormulaPenalty : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public int ID { get; set; }

        [StringLength(20)]
        public string? CompanyID { get; set; }

        [StringLength(20)]
        public string? CustomerID { get; set; }

        [StringLength(50)]
        public string? DueDate { get; set; }

        [StringLength(50)]
        public string? PenaltyType { get; set; }

        public double? PercentageMaxPenalty { get; set; }

        [StringLength(5)]
        public string? Numerator { get; set; }

        [StringLength(5)]
        public string? Denominator { get; set; }

        public string? Description { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}