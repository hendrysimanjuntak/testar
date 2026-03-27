using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.FIN.StopAccrue
{
    public class dtBADownTimeRequest : DataTablesRequest
    {
        public int? ID { get; set; }                         // <- ubah ke nullable jika ingin opsional
        public string? RequestNumber { get; set; }            // string? sudah opsional
        public int? StatusID { get; set; }                    // int? sudah nullable
        public string? OperatorID { get; set; }
        public string? CompanyID { get; set; }
        public string? Status { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public DateTime? PenaltyPeriod { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Attacthment { get; set; }
        public string? Remarks { get; set; }
        public string? ActivityOwner { get; set; }
        public DateTime? CreatedDate { get; set; }            // <-- ubah jadi nullable
        public string? CreatedBy { get; set; }                // <-- ubah jadi nullable jika tidak wajib
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? InvNo { get; set; }
    }
}
