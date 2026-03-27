using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.BAPSValidation
{
    public class vmCheckAmoutApproval
    {
        public string SONumber { get; set; }
        public int BAPSTypeID { get; set; }
        public int SIRO { get; set; }
        //public DateTime StartDateInvoice { get; set; }
    }
}
