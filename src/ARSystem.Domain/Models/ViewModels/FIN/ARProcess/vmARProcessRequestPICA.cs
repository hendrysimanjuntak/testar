using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.ARProcess
{
    public class vmARProcessRequestPICA
    {
        public long InvoiceID { get; set; }
        public int PICATypeID { get; set; }
        public int PICAMajorID { get; set; }
        public int PICADetailID { get; set; }
        public string Remarks { get; set; }
    }
}
