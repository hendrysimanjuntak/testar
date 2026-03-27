using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.StopAccrue
{
    public class vmStopAccrueCriteria
    {
        public int ID { get; set; }
        public int? TrxStopAccrueID { get; set; }
        public int? MstStopAccrueCategoryCaseID { get; set; }
        public int? MstStopAccrueDetailCaseID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? DismantleDate { get; set; }
        public string Remarks { get; set; }
        public string RiskMitigation { get; set; }
        public string ActivityPlan { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }
        public IFormFile? Attachment { get; set; }
        public bool? IsChange { get; set; }
        public List<trxStopAccrueCriteriaSONumber> SONumberList { get; set; }
    }
}
