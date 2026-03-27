using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.SubmitOperator
{
    public class DetailStatusService : IDetailStatusService
    {
        public async Task<List<StatusDto>> GetDetailStatus(int CurrentStatusID, string CustomerID)
        {
            string[] excludedCustomers = { "HCPT", "ISAT", "XL", "SMART" };
            var statusList = new List<StatusDto>();

            if (CurrentStatusID == 10 || CurrentStatusID == 20) //Waiting for AR Collection Verification || CN Internal from AR Process
            {
                if (excludedCustomers.Contains(CustomerID))
                {
                    statusList.Add(new StatusDto { Id = 2, Name = "GR / SAP" });
                }

                statusList.Add(new StatusDto { Id = 1, Name = "Approved" });
                statusList.Add(new StatusDto { Id = 0, Name = "Rejected" });
            }
            else if (CurrentStatusID == 11) //waiting GR / Coupa / SAP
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
