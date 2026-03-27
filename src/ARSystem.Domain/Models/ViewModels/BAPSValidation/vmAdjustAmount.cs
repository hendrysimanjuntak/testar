using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.BAPSValidation
{
    public class vmAdjustAmount
    {
        public decimal InvoiceTotalAmount { get; set; }
        public decimal InvoiceCustomTotalAmount { get; set; }
        public DateTime StartFirstInvoice { get; set; }
        //public int mstBAPSID { get; set; }
        public int mstBAPSTypeID { get; set; }
        public int SIRO { get; set; }
        public string SONumber { get; set; }
    }
}
