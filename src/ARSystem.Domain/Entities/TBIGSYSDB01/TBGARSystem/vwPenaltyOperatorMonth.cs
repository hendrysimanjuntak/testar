using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;


namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwPenaltyOperatorMonth", Schema = "dbo")]
    public class vwPenaltyOperatorMonth
    {
        [Key]
        public int Id { get; set; }
        public string? CustomerID { get; set; }
        public string? StatusID { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal? TotalDPP { get; set; }
        public decimal? PenaltyKeterlambatan { get; set; }
        public double? Percentage { get; set; }
        public double? PercentageAll { get; set; }
    }

}
