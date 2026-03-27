using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.SubmitOperator
{
    public class vmSubmitOperatorRequestSingle
    {
        public long trxInvoiceID { get; set; }
        public int Status { get; set; }
        public List<vmSubmitOperatorDocument> Documents { get; set; }
            = new List<vmSubmitOperatorDocument>();
    }

    public class vmSubmitOperatorDocument
    {
        public long mstDocumentInvoiceID { get; set; }
        public string DocumentType { get; set; }

        public string DocumentName { get; set; }

        public bool IsReceivedARCollection { get; set; }

        public string RemarkARCollection { get; set; }
    }
}
