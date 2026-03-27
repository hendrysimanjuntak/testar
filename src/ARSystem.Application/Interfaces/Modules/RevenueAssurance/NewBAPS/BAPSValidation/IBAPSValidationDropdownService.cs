using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public interface IBAPSValidationDropdownService
    {
        //Task<List<KeyValuePair<string, int?>>> GetDdlSiro(string SONumber);
        //Task<List<KeyValuePair<int, string?>>> GetDdlBAPSType();
        //Task<List<KeyValuePair<int, string>>> GetDdlPowerType();
        //Task<List<KeyValuePair<int, string>>> GetDdlInvoiceType();
        Task<List<KeyValuePair<int, string>>> GetDdlStatusCreateBAPS();
    }
}
