using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public interface IBAPSValidationExcelService
    {
        Task<MemoryStream> ExportBAPSValidationExcel(dtGridBAPSValidation filter);
    }
}
