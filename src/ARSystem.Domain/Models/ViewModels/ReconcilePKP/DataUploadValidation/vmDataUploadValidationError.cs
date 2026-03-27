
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
    public class vmDataUploadValidationError
    {
        public long? trxRABulkTransactionID { get; set; }
        public int? ExcelRowNumber { get; set; }
        public long? trxRABulkTransactionReconcilePKPID { get; set; }
        public int? mstRABulkTransactionValidationID { get; set; }
    }
}
