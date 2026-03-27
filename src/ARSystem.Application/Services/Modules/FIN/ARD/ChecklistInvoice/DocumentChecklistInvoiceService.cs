using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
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

namespace ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice
{
    public class DocumentChecklistInvoiceService : IDocumentChecklistInvoiceService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        public DocumentChecklistInvoiceService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
        }

        public async Task<List<mstDocumentInvoice>> GetDocumentChecklistInvoice(string CustomerID)
        {
            try
            {
                var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

                var mstDocumentInvoice = _serviceProvider.GetRequiredService<ImstDocumentInvoiceService>();

                var result = await mstDocumentInvoice.GetListAsIQueryable(uowAR)
                    .Where(x => x.CustomerID == CustomerID && x.IsActive == true)
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<DocumentChecklistHistoryDto>> GetDocumentChecklistHistory(long trxInvoiceHeaderID)
        {
            var uowAR = _unitOfWorkFactory.Create(
                ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            var trxInvoiceDocumentDetail =
                _serviceProvider.GetRequiredService<ItrxInvoiceDocumentChecklistService>();

            var mstDocumentInvoice =
                _serviceProvider.GetRequiredService<ImstDocumentInvoiceService>();

            var result = await (
                from a in trxInvoiceDocumentDetail
                    .GetListAsIQueryable(uowAR).AsNoTracking()
                join b in mstDocumentInvoice
                    .GetListAsIQueryable(uowAR).AsNoTracking()
                    on a.mstDocumentInvoiceID equals b.ID
                where a.trxInvoiceID == trxInvoiceHeaderID
                select new DocumentChecklistHistoryDto
                {
                    MstDocumentInvoiceID = a.mstDocumentInvoiceID,
                    DocumentName = b.DocumentName,
                    DocumentType = b.DocumentType,
                    IsCheckedARData = a.IsCheckedARData
                }
            ).ToListAsync();

            return result;
        }

        public class DocumentChecklistHistoryDto
        {
            public long? MstDocumentInvoiceID { get; set; }
            public string DocumentName { get; set; }
            public string DocumentType { get; set; }
            public bool? IsCheckedARData { get; set; }
        }
    }
}
