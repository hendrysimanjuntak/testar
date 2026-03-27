using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.FIN.SubmitOperator
{
    public class dtSubmitOperator : DataTablesRequest
    {
        public string? CompanyID { get; set; }
        public string? CustomerID { get; set; }
        public int? StatusVerificationID { get; set; }
        //public int? InvoiceTermTypeID { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}
