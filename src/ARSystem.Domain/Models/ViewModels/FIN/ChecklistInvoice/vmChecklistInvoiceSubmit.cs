using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.ChecklistInvoice
{
    public class vmChecklistInvoiceSubmit
    {
        public long InvoiceId { get; set; }
        //public int StatusID { get; set; }
        //public string Remark { get; set; }
        public List<int> DocumentIDs { get; set; }
    }
}
