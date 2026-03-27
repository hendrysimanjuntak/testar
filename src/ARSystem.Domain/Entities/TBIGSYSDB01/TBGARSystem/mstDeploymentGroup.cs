using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstDeploymentGroup", Schema = "dbo")]
    public class mstDeploymentGroup
    {
        [Key]
        [Required]
        public int DeploymentGroupId { get; set; }

        [Required]
        [Column(TypeName = "varchar(50)")]
        public string DeploymentGroupName { get; set; } = null!;
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }

    }
}
