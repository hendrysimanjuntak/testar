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
    [Table("trxStopAccrueSONumberDocument", Schema = "dbo")]
    public class trxStopAccrueSONumberDocument : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public int trxStopAccrueCriteriaID { get; set; }

        [Required]
        [StringLength(250)]
        public string DocumentName { get; set; } = null!;

        [Required]
        [StringLength(1000)]
        public string DocumentPath { get; set; } = null!;

        [Required]
        public int CountPrint { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
