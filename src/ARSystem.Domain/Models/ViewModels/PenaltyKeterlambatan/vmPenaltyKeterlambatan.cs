using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan
{
    
    public class vmPenaltyKeterlambatann
    {
        public int ID { get; set; }
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public string? DueDate { get; set; }
        public string? PenaltyType { get; set; }
        public double? PercentageMaxPenalty { get; set; }
        public string? Numerator { get; set; }
        public string? Denominator { get; set; }
        public string? Description { get; set; }
    }
}
