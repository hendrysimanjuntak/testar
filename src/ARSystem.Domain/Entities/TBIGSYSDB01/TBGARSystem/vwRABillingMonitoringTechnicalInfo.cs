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
    [Table("vwRABillingMonitoringTechnicalInfo", Schema = "dbo")]
    public class vwRABillingMonitoringTechnicalInfo // ITenantAwareEntity, IAuditableEntity
    {

        public int? ID { get; set; }
        public string? SONumber { get; set; }
        public string? TowerTypeID { get; set; }
        public string? TowerType { get; set; }
        public string? TowerHeight { get; set; }
        public decimal? BuildingHeight { get; set; }
        public string? TowerLeg { get; set; }
        public string? IronType { get; set; }
        public string? FieldType2 { get; set; }
        public string? PowerSource { get; set; }
        public decimal? DayaPower { get; set; }
        public string? ElectricPayment { get; set; }
        //public DateTime? CreatedDate  { get; set; }
        //public string? CreatedBy  { get; set; }
        //public DateTime? UpdatedDate  { get; set; }
        //public string? UpdatedBy  { get; set; }
        //public bool? IsActive  { get; set; }
        //public int? MstCompanyGroupID  { get; set; }
        //public int? MstCompanyID  { get; set; }
    }
}