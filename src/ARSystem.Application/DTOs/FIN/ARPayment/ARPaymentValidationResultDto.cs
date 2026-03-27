using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.FIN.ARPayment
{
    public class ARPaymentValidationResultDto
    {
        public List<ARPaymentValidationRowDto> Records { get; set; } = new();
        public int TotalRows => Records.Count;
        public int ValidRows => Records.Count(r => r.IsValid);
        public int InvalidRows => Records.Count(r => !r.IsValid);
    }
}
