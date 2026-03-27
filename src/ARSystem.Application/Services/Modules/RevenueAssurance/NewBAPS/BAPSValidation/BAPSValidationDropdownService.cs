using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public class BAPSValidationDropdownService : IBAPSValidationDropdownService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IApplicationContext _applicationContext;

        public BAPSValidationDropdownService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext
        )
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
            _applicationContext = applicationContext;
        }

        //public async Task<List<KeyValuePair<string, int?>>> GetDdlSiro(string SONumber)
        //{
        //    var uowTBGSys = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBiGSys);
        //    var trxSTIP = _serviceProvider.GetRequiredService<ItrxSTIPService>();

        //    var result = await trxSTIP.GetListAsIQueryable(uowTBGSys)
        //        .Where(x => x.SONumber == SONumber)
        //        .Select(x => new KeyValuePair<string, int?>(x.SONumber, x.SIRO))
        //        .ToListAsync();

        //    return result;
        //}

        //public async Task<List<KeyValuePair<int, string?>>> GetDdlBAPSType()
        //{
        //    var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
        //    var trxSTIP = _serviceProvider.GetRequiredService<ImstBAPSTypeService>();
        //    var result = await trxSTIP.GetListAsIQueryable(uowAR)
        //        .Select(x => new KeyValuePair<int, string?>(x.ID, x.BapsType))
        //        .ToListAsync();
        //    return result;
        //}

        //public async Task<List<KeyValuePair<int, string>>> GetDdlPowerType()
        //{
        //    var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
        //    var mstBapsPowerType = _serviceProvider.GetRequiredService<ImstBAPSPowerTypeService>();
        //    var result = await mstBapsPowerType.GetListAsIQueryable(uowAR)
        //        .Select(x => new KeyValuePair<int, string>(x.ID, x.PowerType))
        //        .ToListAsync();
        //    return result;
        //}

        //public async Task<List<KeyValuePair<int, string>>> GetDdlInvoiceType()
        //{
        //    var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
        //    var mstInvoiceType = _serviceProvider.GetRequiredService<ImstInvoiceTypeService>();
        //    var result = await mstInvoiceType.GetListAsIQueryable(uowAR)
        //        .Select(x => new KeyValuePair<int, string>(x.ID, x.InvoiceType))
        //        .ToListAsync();
        //    return result;
        //}

        public async Task<List<KeyValuePair<int, string>>> GetDdlStatusCreateBAPS()
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            var mstARActivityStatus = _serviceProvider.GetRequiredService<ImstARActivityStatusService>();
            var result = await mstARActivityStatus.GetListAsIQueryable(uowAR)
                .Where(x => x.mstARActivityID == 2 || x.ID == 7 )
                .Select(x => new KeyValuePair<int, string>(x.ID, x.ActivityStatusName))
                .ToListAsync();
            return result;
        }
    }
}
