using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstOperator", Schema = "dbo")]
    public class mstOperator
    {
        [Column(TypeName = "char(2)")]
        public string? OprCd { get; set; }

        [Required]
        [Column(TypeName = "char(2)")]
        public string OperatorCode { get; set; } = null!;

        [Key]
        [Required]
        [Column(TypeName = "varchar(10)")]
        public string OperatorId { get; set; } = null!;

        [Column(TypeName = "varchar(100)")]
        public string? Operator { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? PopularName { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string? OperatorDesc { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? Address1 { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? Address2 { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? Address3 { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? Telp { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? Fax { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? Hp { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string? ContactPerson { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? Section { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string? Npwp { get; set; }

        [Required]
        [Column(TypeName = "varchar(12)")]
        public string CreatedBy { get; set; } = null!;

        [Required]
        public DateTime? CreatedDate { get; set; }

        [Column(TypeName = "char(2)")]
        public string? iCustomerID_EIS { get; set; }

        [Column(TypeName = "varchar(20)")]
        public string? LastId { get; set; }
    }
}
