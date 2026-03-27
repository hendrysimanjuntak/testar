using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstSOWTenant", Schema = "dbo")]
    public class mstSOWTenant
    {
        [Key]
        [Required]
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string TenantType { get; set; } = null!;

        [Required]
        [StringLength(150)]
        public string TenantTypeCategory { get; set; } = null!;

        [Required]
        [StringLength(150)]
        public string TenantTypeChief { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string Chief { get; set; } = null!;

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string CreatedBy { get; set; } = null!;

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}