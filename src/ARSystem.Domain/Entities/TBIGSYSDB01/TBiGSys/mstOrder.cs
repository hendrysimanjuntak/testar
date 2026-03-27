using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys
{
    [Table("mstOrder", Schema = "dbo")]
    public class mstOrder
    {
        [Key]
        [StringLength(20)]
        public string SONumber { get; set; }

        [StringLength(30)]
        public string? TenantID { get; set; }

        public int? ProductID { get; set; }

        public int? SOWCustomerProductID { get; set; }

        public int? ColoTypeID { get; set; }

        [StringLength(5)]
        public string? CompanyID { get; set; }

        [StringLength(20)]
        public string? AccountManagerID { get; set; }

        [StringLength(20)]
        public string? LeadProjectManagerID { get; set; }

        [StringLength(20)]
        public string? ProjectDirectorPDIID { get; set; }

        [StringLength(20)]
        public string? SitacOfficerID { get; set; }

        [StringLength(20)]
        public string? FieldControllerID { get; set; }

        [StringLength(20)]
        public string? SitacSpecialistID { get; set; }

        public decimal? PLNPowerKVA { get; set; }

        public int? SitacTypeID { get; set; }

        public int? ShelterTypeID { get; set; }

        [StringLength(20)]
        public string? PMSitac { get; set; }

        [StringLength(20)]
        public string? PMCME { get; set; }

        public int? STIPApprovalStatus { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(20)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }
    }
}
