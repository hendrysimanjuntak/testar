using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.FIN.ARPayment
{
    public record RealtimeProgressDto(
        int Percent,
        string Message,
        ARPaymentValidationRowDto Record
    );
}
