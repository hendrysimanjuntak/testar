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
    [Table("mstDocumentTemplate", Schema = "dbo")]
    public class mstDocumentTemplate : IAuditableEntity, ITenantAwareEntity
    {
        [Key]
        public int ID { get; set; }

        [StringLength(20)]
        public string Module { get; set; }

        [StringLength(20)]
        public string DocumentName { get; set; }

        [StringLength(20)]
        public string? VariableCode { get; set; }
        public string Body { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
    }
}
