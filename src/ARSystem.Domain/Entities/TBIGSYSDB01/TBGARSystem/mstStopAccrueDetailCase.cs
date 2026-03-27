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
    [Table("mstStopAccrueDetailCase", Schema = "dbo")]
    public class mstStopAccrueDetailCase : IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public int mstStopAccrueCategoryCaseID { get; set; }

        [Required]
        [StringLength(100)]
        public string DetailName { get; set; } = null!;

        [StringLength(50)]
        public string? Directorate { get; set; }

        [StringLength(50)]
        public string? PICDivision { get; set; }

        [StringLength(50)]
        public string? PICPositionCode { get; set; }

        [StringLength(100)]
        public string? RootCause { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(1000)]
        public string? PreventiveSolution { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
