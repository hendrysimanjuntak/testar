using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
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
    public class ARProcessDocumentService : IARProcessDocumentService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IApplicationContext _applicationContext;

        public ARProcessDocumentService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext)
        {
            _serviceProvider = serviceProvider;
            _unitOfWorkFactory = unitOfWorkFactory;
            _applicationContext = applicationContext;
        }

        public async Task<trxARDocument> GetDocument(long InvoiceID)
        {
            try
            {
                var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
                var trxARDocumentService = _serviceProvider.GetRequiredService<ItrxARDocumentService>();
                var trxARProcessService = _serviceProvider.GetRequiredService<ItrxARProcessService>();

                var trxARProcessID = await trxARProcessService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => x.trxInvoiceID == InvoiceID && x.IsActive == true)
                    .Select(x => x.ID)
                    .FirstOrDefaultAsync();

                var document = await trxARDocumentService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => x.trxID == trxARProcessID.ToString() && x.Modul == "ARProcess" && x.IsActive == true)
                    .FirstOrDefaultAsync();

                return document;

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
