using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess;
using ARSystem.Domain.Entities.HTBGDBS03.HR_TBG;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARProcess
{
    public class PICInternalService : IPICInternalService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;

        public PICInternalService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
        }

        public async Task<List<PICInternalDto>> GetPICInternalList()
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.HTBGDBS03_HR_TBG);
            var MF_EMPLOYEEService = _serviceProvider.GetRequiredService<IMF_EMPLOYEEService>();

            return await MF_EMPLOYEEService
                .GetListAsIQueryable(uowAR)
                .Where(x => x.Resign_status == "N" && x.DepartmentCode == "DE343")
                .Select(x => new PICInternalDto
                {
                    EmployeeId = x.Employ_Id,
                    EmployeeName = x.name
                })
                .ToListAsync();
        }


        public class PICInternalDto
        {
            public string EmployeeId { get; set; }
            public string EmployeeName { get; set; }
        }
    }
}
