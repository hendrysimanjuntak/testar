using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("trxProjectActivity", Schema = "dbo")]
    public class trxProjectActivity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrxProjectActivityID { get; set; }

        [Required]
        [MaxLength(20)]
        public string SONumber { get; set; }

        [Required]
        public int ProjectActivityProductID { get; set; }

        [Required]
        public int Sort { get; set; }

        [Required]
        public int Duration { get; set; }

        [Required]
        public DateTime StartPlan { get; set; }

        [Required]
        public DateTime FinishPlan { get; set; }

        [Required]
        public DateTime StartForecast { get; set; }

        [Required]
        public DateTime FinishForecast { get; set; }

        public DateTime? StartActual { get; set; }
        public DateTime? FinishActual { get; set; }

        public int? ActualProjectActivitySubProductID { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string CreatedBy { get; set; }

        public DateTime? UpdateDate { get; set; }

        [MaxLength(20)]
        public string? UpdateBy { get; set; }
    }
}
