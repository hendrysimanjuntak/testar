using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky
{
    public class BAPSValidationBulkyDetailService : IBAPSValidationBulkyDetailService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IvwRABAPSValidationBulkyEditDetailService _ivwRABAPSValidationBulkyEditDetailService;
        private readonly IvwRABapsValidationBulkyDetailService _IvwRABapsValidationBulkyDetailService;
        public BAPSValidationBulkyDetailService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IvwRABAPSValidationBulkyEditDetailService vwRABAPSValidationBulkyEditDetailService,
            IvwRABapsValidationBulkyDetailService vwRABapsValidationBulkyDetailService)
        {
            _serviceProvider = serviceProvider;
            _unitOfWorkFactory = unitOfWorkFactory;
            _ivwRABAPSValidationBulkyEditDetailService = vwRABAPSValidationBulkyEditDetailService;
            _IvwRABapsValidationBulkyDetailService = vwRABapsValidationBulkyDetailService;
        }
        public async Task<vwRABapsValidationBulkyDetail?> GetDetailBySONumberGroupID(long TrxARSONumberGroupID)
        {
            try
            {
                var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
                return await _IvwRABapsValidationBulkyDetailService
                    .GetListAsIQueryable(uowAR)
                    .FirstOrDefaultAsync(x => x.TrxARSONumberGroupID == TrxARSONumberGroupID);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<vwRABAPSValidationBulkyEditDetail> GetEditDetailBAPSValidationBulky(long trxARSONumberGroupID)
        {
            try
            {
                var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
                return await _ivwRABAPSValidationBulkyEditDetailService
                    .GetListAsIQueryable(uowAR)
                    .FirstOrDefaultAsync(x => x.ID == trxARSONumberGroupID);
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}