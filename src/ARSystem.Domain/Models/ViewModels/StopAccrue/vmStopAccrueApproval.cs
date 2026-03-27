using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.StopAccrue
{
    public class vmStopAccrueApproval
    {
        public int trxStopAccrueID { get; set; }
        public int mstStopAccrueStatusID { get; set; }
        public string Decision { get; set; }
        public string ApprovalRemarks { get; set; }

    }
}
