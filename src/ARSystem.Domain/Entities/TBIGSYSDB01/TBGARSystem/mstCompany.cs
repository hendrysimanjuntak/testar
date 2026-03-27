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
    [Table("mstCompany", Schema = "dbo")]
    public class mstCompany : IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Karena ID tidak auto increment
        public int ID { get; set; }

        [Required]
        public int CompanyID { get; set; }

        [Required]
        public int CompanyGroupID { get; set; }
        public string? CompanyAlias { get; set; }
        public string? CompanyCode { get; set; }

        [Required]
        [StringLength(50)]
        public string CompanyName { get; set; }
        
        //public string? CompanyCode { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
