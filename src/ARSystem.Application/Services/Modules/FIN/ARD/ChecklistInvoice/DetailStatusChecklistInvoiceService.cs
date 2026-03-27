using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice
{
    public class DetailStatusChecklistInvoiceService : IDetailStatusChecklistInvoiceService
    {
        public async Task<List<StatusDto>> GetDetailStatus(int CurrentStatusID, string CustomerID)
        {
            string[] excludedCustomers = { "HCPT", "ISAT", "XL", "SMART" };
            var statusList = new List<StatusDto>();

            if (CurrentStatusID == 9) 
            {
                if (excludedCustomers.Contains(CustomerID))
                {
                    statusList.Add(new StatusDto { Id = 2, Name = "GR / Coupa / SAP" });
                }

                statusList.Add(new StatusDto { Id = 1, Name = "Approved" });
                statusList.Add(new StatusDto { Id = 0, Name = "Rejected" });
            }
            else if (CurrentStatusID == 13)
            {
                statusList.Add(new StatusDto { Id = 1, Name = "Approved" });
                statusList.Add(new StatusDto { Id = 0, Name = "Rejected" });
            }

            return await Task.FromResult(statusList);
        }

        public class StatusDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}
