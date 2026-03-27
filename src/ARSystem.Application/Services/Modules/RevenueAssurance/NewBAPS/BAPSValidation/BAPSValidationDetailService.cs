using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Castle.Core.Resource;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public class BAPSValidationDetailService : IBAPSValidationDetailService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IvwRABapsValidationDetailService _IvwRABapsValidationDetailService;
        private readonly IvwRABAPSValidationEditDetailService _ivwRABAPSValidationEditDetailService;
        private readonly IApplicationContext _applicationContext;
        private readonly CurrentUser _user;
        public BAPSValidationDetailService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IvwRABapsValidationDetailService vwRABapsValidationDetailService,
            IvwRABAPSValidationEditDetailService vwRABAPSValidationEditDetailService,
            IApplicationContext applicationContext
        )
        {
            _IvwRABapsValidationDetailService = vwRABapsValidationDetailService;
            _ivwRABAPSValidationEditDetailService = vwRABAPSValidationEditDetailService;
            _serviceProvider = serviceProvider;
            _unitOfWorkFactory = unitOfWorkFactory;
            _applicationContext = applicationContext;

            _user = _applicationContext.User;
        }
        public async Task<vwRABapsValidationDetail?> GetDetailBySONumber(long TrxARSONumberGroupID)
        {
            try
            {
                var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
                return await _IvwRABapsValidationDetailService
                    .GetListAsIQueryable(uowAR)
                    .FirstOrDefaultAsync(x => x.TrxARSONumberGroupID == TrxARSONumberGroupID);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<FODto> GetDetailFO(string SONumber)
        {
            var result = new FODto();

            try
            {
                using var uowTbgsys = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBiGSys);

                var trxATPService = _serviceProvider.GetRequiredService<ItrxATPService>();
                var trxSTIPService = _serviceProvider.GetRequiredService<ItrxSTIPService>();

                var foData = await trxATPService.GetListAsIQueryable(uowTbgsys)
                    .Where(x => x.SONumber == SONumber)
                    .Select(x => new { x.Distance })
                    .FirstOrDefaultAsync();

                //result.FOLength = foData.Distance ?? 0;
                result.FOLength = foData?.Distance ?? 0;


                var stipData = await trxSTIPService.GetListAsIQueryable(uowTbgsys)
                    .Where(x => x.SONumber == SONumber)
                    .Select(x => new
                    {
                        PriceAmount = (decimal?)x.PriceAmount ?? 0,
                        OmPrice = (decimal?)x.OMPrice ?? 0
                    })
                    .FirstOrDefaultAsync();

                decimal baseLease = 0;
                if (stipData != null)
                    baseLease = stipData.PriceAmount - stipData.OmPrice;

                result.BaseLeasePriceFO = result.FOLength * baseLease / 1000;

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<StipPriceDto> GetDetailBasePrice(string SONumber)
        {
            try
            {
                var uowTBGSys = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBiGSys);
                var trxSTIPService = _serviceProvider.GetRequiredService<ItrxSTIPService>().GetListAsIQueryable(uowTBGSys);
                var mstPriceService = _serviceProvider.GetRequiredService<ImstPriceService>().GetListAsIQueryable(uowTBGSys);

                var result = await (from stip in trxSTIPService
                                    join price in mstPriceService
                                        on stip.PriceID equals price.PriceID
                                    where stip.SONumber == SONumber
                                    select new StipPriceDto
                                    {
                                        First5Year = price.First5Year ?? 0m,
                                        OMPrice = price.OMPrice ?? 0m,
                                        SONumber = stip.SONumber
                                    })
                            .Distinct()
                            .FirstOrDefaultAsync();

                return result;
            }
            catch (Exception)
            {
                throw; 
            }
        }

        public async Task<vwRABAPSValidationEditDetail> GetEditDetail(long trxARSONumberGroupID)
        {
            try
            {
                var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
                return await _ivwRABAPSValidationEditDetailService
                    .GetListAsIQueryable(uowAR)
                    .FirstOrDefaultAsync(x => x.ID == trxARSONumberGroupID);
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public class FODto
        {
            public decimal FOLength { get; set; }
            public decimal? BaseLeasePriceFO { get; set; }
        }
        public class StipPriceDto
        {
            public decimal First5Year { get; set; }
            public decimal OMPrice { get; set; }
            public string SONumber { get; set; }
        }
    }
}
