using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("trxSTIP", Schema = "dbo")]
    public class trxSTIP
    {
        [Key]
        [StringLength(50)]
        public string STIPNumber { get; set; } = null!;

        [StringLength(20)]
        public string? SONumber { get; set; }

        public int? STIPID { get; set; }
        public int? PriceID { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? OMPrice { get; set; }

        [Column(TypeName = "numeric(21,2)")]
        public decimal? PriceAmount { get; set; }

        public int? ProjectNameID { get; set; }
        public int? BatchID { get; set; }

        public DateTime? STIPInputRequestDate { get; set; }

        [StringLength(50)]
        public string? ProjectInitiator { get; set; }

        [StringLength(100)]
        public string? SPKWOLOINumber { get; set; }

        public DateTime? DRMDate { get; set; }
        public DateTime? RFITargetDate { get; set; }

        public int? RentalHolidayPeriode { get; set; }

        [StringLength(20)]
        public string? RentalHolidayPeriodeType { get; set; }

        [StringLength(20)]
        public string? RentalHolidayCategory { get; set; }

        public int? FINSLDMatrixID { get; set; }
        public int? LeasePeriod { get; set; }

        public DateTime? LeasePeriodFrom { get; set; }
        public DateTime? LeasePeriodTo { get; set; }

        [StringLength(100)]
        public string? MLANumber { get; set; }

        public DateTime? MLADate { get; set; }

        public int? SIRO { get; set; }

        public string? Remark { get; set; }

        [StringLength(20)]
        public string? Inputter { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(20)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }
    }
}
