using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.FIN.ARPayment
{
    public record CheckpointProgressDto(
        int Percent,
        string Message,
        string Status,
        int ProcessedRows
    );
}
