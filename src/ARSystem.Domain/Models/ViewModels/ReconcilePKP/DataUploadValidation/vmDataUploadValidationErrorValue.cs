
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

namespace ARSystem.Domain.Models.ViewModels.ReconcilePKP.DataUploadValidation
{
    public class vmDataUploadValidationErrorValue
    {
        public long? trxRABulkTransactionID { get; set; }
        public int? ExcelRowNumber { get; set; }
        public long? trxRABulkTransactionReconcilePKPValidationID { get; set; }
        public int? mstRABulkTransactionValidationID { get; set; }
        public int? mstRABulkTransactionValidationColumnID { get; set; }
        public string? ErrorValue { get; set; }
    }
}
