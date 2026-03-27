using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFTTHDashboard", Schema = "dbo")]
    public class trxFTTHDashboard
    {
        [Key]
        [Column(TypeName = "varchar(100)")]
        public string HomepassId { get; set; } = null!;

        [Column(TypeName = "varchar(30)")]
        public string ClusterCode { get; set; } = null!;

        [Column(TypeName = "varchar(255)")]
        public string? ClusterName { get; set; } = null!;

        public DateTime? RFADate { get; set; }
        public int TenantStatusId { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? TenantStatusName { get; set; } = null!;

        [Column(TypeName = "varchar(10)")]
        public string CustomerId { get; set; } = null!;
        public int RegionId { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? RegionName { get; set; } = null!;
        public int GroupDeploymentNumber { get; set; }
        public int Amount { get; set; }
    }
}

