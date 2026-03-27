
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.ReconcilePKP.BulkProcessMonitoring
{
    public class vmBulkProcessMonitoring
    {
        public long? ID { get; set; }
        public string? RequestNumber { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? RequestDateString { get; set; }
        public string? RequestorID { get; set; }
        public string? RequestorName { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public int? StatusProcessID { get; set; }
        public string? StatusProcessName { get; set; }
        public int? ModuleID { get; set; }
        public string? ModuleName { get; set; }
        public int? TotalData { get; set; }
        public int? TotalFailed { get; set; }
        public bool? IsActive { get; set; }
        public string? IsActiveString { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        public TimeSpan? LastDuration { get; set; }
        public long? trxBulkTransactionID { get; set; }
        public long? trxReconcilePKPID { get; set; }
        public string? ProcessValidType { get; set; }
    }

}
