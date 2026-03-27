using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("stgStopAccrueCapex", Schema = "dbo")]
    public class stgStopAccrueCapex
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [StringLength(20)]
        public string? SONumber { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AmountOrder { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AmountCancel { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AmountCapex { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
