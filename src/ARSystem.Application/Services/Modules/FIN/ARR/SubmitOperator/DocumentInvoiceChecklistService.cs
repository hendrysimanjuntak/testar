using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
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

namespace ARSystem.Application.Services.Modules.FIN.ARR.SubmitOperator
{
    public class DocumentInvoiceChecklistService : IDocumentInvoiceChecklistService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;

        public DocumentInvoiceChecklistService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
        }

        public async Task<List<vwDocumentInvoiceChecklist>> GetDocumentInvoiceChecklist(long trxInvoiceID)
        {
            try
            {
                var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
                var vwDocumentInvoiceChecklistService = _serviceProvider.GetRequiredService<IvwDocumentInvoiceChecklistService>();
                var result = await vwDocumentInvoiceChecklistService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => x.trxInvoiceID == trxInvoiceID)
                    .ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
