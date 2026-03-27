using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstEmployee", Schema = "dbo")]
    public class mstEmployee : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string? Employ_Id { get; set; }

        [StringLength(50)]
        public string? Employ_Id_TBGSYS { get; set; }

        [StringLength(50)]
        public string? Badge_Id { get; set; }

        public string? name { get; set; }

        public string? nick_name { get; set; }

        public decimal? Gender_code { get; set; }

        public string? Place_of_Birth { get; set; }

        public DateTime? Date_of_Birth { get; set; }

        public decimal? Religion_code { get; set; }

        public decimal? Marital_Status_code { get; set; }

        public decimal? Blood_Type_code { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? Zip_code { get; set; }

        public string? Phone { get; set; }

        public string? HP_No { get; set; }

        public string? Email { get; set; }

        public string? ID_No { get; set; }

        public string? ID_Address { get; set; }

        public string? ID_City { get; set; }

        public string? ID_Zip_code { get; set; }

        public string? Certificated_No { get; set; }

        public DateTime? Join_Date { get; set; }

        public DateTime? Effective_Date { get; set; }

        public string? Resign_status { get; set; }

        public DateTime? Resign_Date { get; set; }

        public decimal? Job_status_code { get; set; }

        public decimal? Employee_status_code { get; set; }

        public DateTime? Expired_status { get; set; }

        public decimal? Contract_Extend { get; set; }

        public string? Scheduling_Shift { get; set; }

        public string? Shift { get; set; }

        public decimal? Tax_Status_code { get; set; }

        public string? Tax_calculation { get; set; }

        public string? NPWP_No { get; set; }

        public DateTime? NPWP_Date { get; set; }

        public string? Jamsostek_No { get; set; }

        public DateTime? Jamsostek_Date { get; set; }

        public string? DPLK_No { get; set; }

        public DateTime? DPLK_Date { get; set; }

        public decimal? Emp_Contribution { get; set; }

        public decimal? Company_code { get; set; }

        [StringLength(50)]
        public string? Branch_code { get; set; }

        [StringLength(50)]
        public string? Directorate_code { get; set; }

        [StringLength(50)]
        public string? Division_code { get; set; }

        [StringLength(50)]
        public string? Department_code { get; set; }

        [StringLength(50)]
        public string? Section_code { get; set; }

        [StringLength(50)]
        public string? Job_Title_code { get; set; }

        public decimal? Grade_code { get; set; }

        public string? Sub_Grade { get; set; }

        [StringLength(50)]
        public string? Report_Code { get; set; }

        public string? payment_type { get; set; }

        [StringLength(50)]
        public string? bank_code { get; set; }

        public string? Account_No { get; set; }

        public string? Account_name { get; set; }

        public DateTime? Audit_Date { get; set; }

        [StringLength(50)]
        public string? Audit_User { get; set; }

        [StringLength(50)]
        public string? PositionCode { get; set; }

        [StringLength(100)]
        public string? PositionName { get; set; }

        [StringLength(50)]
        public string? DepartmentCode { get; set; }

        [StringLength(100)]
        public string? DepartmentName { get; set; }

        [StringLength(50)]
        public string? DivisionCode { get; set; }

        [StringLength(100)]
        public string? DivisionName { get; set; }

        [StringLength(50)]
        public string? DirectorateCode { get; set; }

        [StringLength(100)]
        public string? DirectorateName { get; set; }

        [StringLength(50)]
        public string? Employ_Id_HCIS { get; set; }

        [StringLength(100)]
        public string? Level_Position { get; set; }

        [StringLength(2)]
        public string? LevelPositionID { get; set; }

        public int? IDVendOS { get; set; }

        [StringLength(20)]
        public string? JobTitleID { get; set; }

        [StringLength(150)]
        public string? JobTitleName { get; set; }

        [StringLength(2)]
        public string? WorkLocation { get; set; }

        [StringLength(50)]
        public string? MovementType { get; set; }

        public DateTime? married_date { get; set; }

        [StringLength(20)]
        public string? JobTitleShadowID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
