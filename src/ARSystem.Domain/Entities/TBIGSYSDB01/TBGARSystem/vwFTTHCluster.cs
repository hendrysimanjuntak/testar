using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwFTTHCluster", Schema = "dbo")]
    public class vwFTTHCluster
    {
        [Key]
        [Column(TypeName = "varchar(30)")]
        public string ClusterCode { get; set; } = null!;

        [Column(TypeName = "varchar(255)")]
        public string ClusterName { get; set; } = null!;

        [Column(TypeName = "varchar(288)")]
        public string Cluster { get; set; } = null!;
        public int? ResidenceID { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}

