using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models.ViewModels.FIN.SubmitOperator;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.SubmitOperator
{
    public class SubmitOperatorDetailService : ISubmitOperatorDetailService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;

        public SubmitOperatorDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
        }

        public async Task<vmSubmitOperatorDetail> GetSubmitOperatorDetail(long trxInvoiceID)
        {
            try
            {
                using var uowAR =
                    _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

                var trxSubmitOperatorService =
                    _serviceProvider.GetRequiredService<ItrxSubmitOperatorService>();

                var mstSubmitOperatorStatusService =
                    _serviceProvider.GetRequiredService<ImstSubmitOperatorStatusService>();

                // 🔹 ambil data submit operator terakhir
                var submitOperator =
                    await trxSubmitOperatorService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking()
                        .Where(x =>
                            x.trxInvoiceID == trxInvoiceID &&
                            x.IsActive == true)
                        .OrderByDescending(x => x.CreatedDate)
                        .FirstOrDefaultAsync();

                if (submitOperator == null)
                    return null;

                var status =
                    await mstSubmitOperatorStatusService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking()
                        .Where(x => x.ID == submitOperator.mstSubmitOperatorStatusID)
                        .Select(x => new
                        {
                            x.ID,
                            x.StatusName
                        })
                        .FirstOrDefaultAsync();

                return new vmSubmitOperatorDetail
                {
                    StatusID = submitOperator.mstSubmitOperatorStatusID,
                    StatusName = status?.StatusName,
                    Remark = submitOperator.Remarks
                };
            }
            catch (Exception)
            {
                throw;
            }
        }



    }
}
