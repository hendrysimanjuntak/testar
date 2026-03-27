using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxDropFODistance")]
    public class trxDropFODistance
    {
        [Key]
        [Column(TypeName = "varchar(20)")]
        public string SONumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Distance { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "varchar(20)")]
        public string CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedDate { get; set; }

        [Column(TypeName = "varchar(20)")]
        public string? UpdatedBy { get; set; }
    }
}
