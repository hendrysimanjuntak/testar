using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.FIN.ARPayment
{
    public class BulkyValidationProgressDto
    {
        public string ProcessId { get; set; }
        public string Status { get; set; }
        public int Percent { get; set; }
        public string Message { get; set; }
        public List<ARPaymentValidationRowDto> Records { get; set; } = new List<ARPaymentValidationRowDto>();
        public bool Append { get; set; }
    }
}
