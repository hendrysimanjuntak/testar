using ARSystem.Application.DTOs.Finance.ARD.Invoices.TaxInvoice;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Enums.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.Datatables.FIN.Invoices.TaxInvoice;
using ARSystem.Domain.Models.ViewModels;
using ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice;
using ARSystem.Infrastructure.Data;
using Castle.Core.Resource;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ARSystem.Application.Services.Modules.FIN.ARD.Invoices
{
	public class TaxInvoiceApprovalService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext, ItrxARDTaxInvoiceEditService trxEditService) : ITaxInvoiceApprovalService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        private readonly ItrxARDTaxInvoiceEditService _trxEditService = trxEditService;

        public async Task<vmTaxInvoiceEdit> Update(vmTaxInvoiceEdit param)
        {
            var result = new vmTaxInvoiceEdit();
            using var uow = unitOfWorkFactory.Create();

            try
            {
                await uow.BeginTransactionAsync();

                List<trxARDTaxInvoiceEdit> dataEditList = await pGetListTaxInvoiceEdit(param);

                if (param.Decision == LogDecision.Approve)
                {
                    /// UPDATE Status Done trxHeaderEdit 
                    var TaxInvoiceEditList = new List<trxARDTaxInvoiceEdit>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingUpdateTaxInvoiceEdit(trxEdit, (int)TaxInvoiceStatus.TaxApproved);
                        TaxInvoiceEditList.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<ItrxARDTaxInvoiceEditService>().UpdateBulkAsync(uow, TaxInvoiceEditList);
                    await uow.SaveChangesAsync();

                    /// Create Log trxHeaderEdit 
                    var LogTaxInvoiceEditList = new List<logARDTaxInvoiceEdit>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingLogTaxInvoiceEdit(trxEdit, (int)TaxInvoiceStatus.TaxApproved);
                        LogTaxInvoiceEditList.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<IlogARDTaxInvoiceEditService>().AddBulkAsync(uow, LogTaxInvoiceEditList);
                    await uow.SaveChangesAsync();

                    /// UPDATE trxHeader
                    var TaxInvoiceList = new List<trxARDTaxInvoice>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingUpdateTaxInvoice(trxEdit, (int)TaxInvoiceStatus.TaxApproved);
                        TaxInvoiceList.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<ItrxARDTaxInvoiceService>().UpdateBulkAsync(uow, TaxInvoiceList);
                    await uow.SaveChangesAsync();

                    /// Create Log trxHeader
                    var LogTaxInvoiceList = new List<logARDTaxInvoice>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingLogTaxInvoice(trxEdit, (int)TaxInvoiceStatus.TaxApproved);
                        LogTaxInvoiceList.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<IlogARDTaxInvoiceService>().AddBulkAsync(uow, LogTaxInvoiceList);
                    await uow.SaveChangesAsync();

                    /// Create Log Approval = Approve
                    var logApproval = new List<logARDTaxInvoiceApproval>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingLogARDTaxInvoiceApproval(trxEdit.ID, trxEdit.trxARDTaxInvoiceID, trxEdit.RequestNumber, (int)TaxInvoiceStatus.TaxApproved, LogDecision.Approve, LogMessage.Approve);
                        logApproval.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<IlogARDTaxInvoiceApprovalService>().AddBulkAsync(uow, logApproval);
                    await uow.SaveChangesAsync();

                    result.TotalApprove = dataEditList.Count();
                }
                else if (param.Decision == LogDecision.Reject)
                {
                    /// UPDATE Status Waiting Approval trxHeaderEdit 
                    var TaxInvoiceEditList = new List<trxARDTaxInvoiceEdit>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingUpdateTaxInvoiceEdit(trxEdit, (int)TaxInvoiceStatus.TaxRejected);
                        TaxInvoiceEditList.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<ItrxARDTaxInvoiceEditService>().UpdateBulkAsync(uow, TaxInvoiceEditList);
                    await uow.SaveChangesAsync();

                    /// Create Log trxHeaderEdit 
                    var LogTaxInvoiceEditList = new List<logARDTaxInvoiceEdit>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingLogTaxInvoiceEdit(trxEdit, (int)TaxInvoiceStatus.TaxRejected);
                        LogTaxInvoiceEditList.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<IlogARDTaxInvoiceEditService>().AddBulkAsync(uow, LogTaxInvoiceEditList);
                    await uow.SaveChangesAsync();

                    /// Create Log Approval = Reject
                    var logApproval = new List<logARDTaxInvoiceApproval>();
                    foreach (trxARDTaxInvoiceEdit trxEdit in dataEditList)
                    {
                        var entity = pMappingLogARDTaxInvoiceApproval(trxEdit.ID, trxEdit.trxARDTaxInvoiceID, trxEdit.RequestNumber, (int)TaxInvoiceStatus.TaxRejected, LogDecision.Reject, LogMessage.Reject);
                        logApproval.Add(entity);
                    }
                    await serviceProvider.GetRequiredService<IlogARDTaxInvoiceApprovalService>().AddBulkAsync(uow, logApproval);
                    await uow.SaveChangesAsync();

                    result.TotalReject = dataEditList.Count();
                }

                await uow.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }

        #region Private
        private async Task<List<trxARDTaxInvoiceEdit>> pGetListTaxInvoiceEdit(vmTaxInvoiceEdit param)
        {
            Expression<Func<trxARDTaxInvoiceEdit, bool>> customFilter = f => true;
            var idEditList = param.TaxInvoiceEditIDList;

            if (idEditList != null && idEditList.Any())
            {
                customFilter = _trxEditService.CombineFiltersHelper(customFilter, f => idEditList.Contains(f.ID))!;
            }

            var trxEditList = await _trxEditService.GetListAsync(filter: customFilter).ConfigureAwait(false);

            return (List<trxARDTaxInvoiceEdit>)trxEditList;
        }

        private trxARDTaxInvoice pMappingUpdateTaxInvoice(trxARDTaxInvoiceEdit param, int status)
        {
            return new trxARDTaxInvoice
            {
                ID = param.trxARDTaxInvoiceID,
                mstARDTaxInvoiceStatusID = status,
                RequestNumber = param.RequestNumber,
                RequestDate = param.EditRequestDate,
                Requestor = param.EditRequestor,
                InvoiceNumber = param.InvoiceNumber,
                TaxInvoiceNumber = param.TaxInvoiceNumber,
                TaxInvoiceDate = param.TaxInvoiceDate,
                MstCompanyGroupID = param.MstCompanyGroupID,
                MstCompanyID = param.MstCompanyID,
                IsActive = param.IsActive,
                CreatedBy = param.CreatedBy,
                CreatedDate = param.CreatedDate,
                UpdatedBy = _user.UserId,
                UpdatedDate = _dtNow
            };
        }

        private logARDTaxInvoice pMappingLogTaxInvoice(trxARDTaxInvoiceEdit trx, int statusID)
        {
            return new logARDTaxInvoice
            {
                trxARDTaxInvoiceID = trx.trxARDTaxInvoiceID,
                mstARDTaxInvoiceStatusID = statusID,
                RequestNumber = trx.RequestNumber,
                RequestDate = trx.EditRequestDate,
                Requestor = trx.EditRequestor,
                InvoiceNumber = trx.InvoiceNumber,
                TaxInvoiceNumber = trx.TaxInvoiceNumber,
                TaxInvoiceDate = trx.TaxInvoiceDate,
                MstCompanyGroupID = trx.MstCompanyGroupID,
                MstCompanyID = trx.MstCompanyID,
                IsActive = trx.IsActive,
                CreatedBy = _user.UserId,
                CreatedDate = _dtNow
            };
        }

        private trxARDTaxInvoiceEdit pMappingUpdateTaxInvoiceEdit(trxARDTaxInvoiceEdit trxEdit, int statusID)
        {
            return new trxARDTaxInvoiceEdit
            {
                ID = trxEdit.ID,
                mstARDTaxInvoiceStatusID = statusID,
                trxARDTaxInvoiceID = trxEdit.trxARDTaxInvoiceID,
                RequestNumber = trxEdit.RequestNumber,
                EditRequestDate = trxEdit.EditRequestDate,
                EditRequestor = trxEdit.EditRequestor,
                InvoiceNumber = trxEdit.InvoiceNumber,
                TaxInvoiceNumber = trxEdit.TaxInvoiceNumber,
                TaxInvoiceDate = trxEdit.TaxInvoiceDate,
                Remarks = trxEdit.Remarks,
                MstCompanyGroupID = trxEdit.MstCompanyGroupID,
                MstCompanyID = trxEdit.MstCompanyID,
                IsActive = trxEdit.IsActive,
                CreatedBy = trxEdit.CreatedBy,
                CreatedDate = trxEdit.CreatedDate,
                UpdatedBy = _user.UserId,
                UpdatedDate = _dtNow
            };
        }

        private logARDTaxInvoiceEdit pMappingLogTaxInvoiceEdit(trxARDTaxInvoiceEdit trx, int statusID)
        {
            return new logARDTaxInvoiceEdit
            {
                trxARDTaxInvoiceEditID = trx.ID,
                trxARDTaxInvoiceID = trx.trxARDTaxInvoiceID,
                mstARDTaxInvoiceStatusID = statusID,
                RequestNumber = trx.RequestNumber,
                EditRequestDate = trx.EditRequestDate,
                EditRequestor = trx.EditRequestor,
                InvoiceNumber = trx.InvoiceNumber,
                TaxInvoiceNumber = trx.TaxInvoiceNumber,
                TaxInvoiceDate = trx.TaxInvoiceDate,
                Remarks = trx.Remarks,
                MstCompanyGroupID = trx.MstCompanyGroupID,
                MstCompanyID = trx.MstCompanyID,
                IsActive = true,
                CreatedBy = _user.UserId,
                CreatedDate = _dtNow,
            };
        }

        private logARDTaxInvoiceApproval pMappingLogARDTaxInvoiceApproval(long trxARDTaxInvoiceEditID, long trxARDTaxInvoiceID, string requestNumber, int status, string decision, string remarks)
        {
            return new logARDTaxInvoiceApproval
            {
                trxARDTaxInvoiceEditID = trxARDTaxInvoiceEditID,
                trxARDTaxInvoiceID = trxARDTaxInvoiceID,
              
                RequestNumber = requestNumber,
                mstARDTaxInvoiceStatusID = status,

                Decision = decision,
                Remarks = remarks,

                ActionBy = _user.EmployeeID,
                CreatedBy = _user.UserId,
                CreatedDate = _dtNow,
            };
        }

        private DateTime pToSqlDateTime(string date)
        {
            var result = DateTime.ParseExact(
            date,
            "dd-MM-yyyy",
            CultureInfo.InvariantCulture
            );
            return result;
        }

        private static string? GetString(DataRow row, string columnName)
        {
            string normalize(string s) => s.Trim().Replace(" ", "").ToLower();

            var col = row.Table.Columns
                .Cast<DataColumn>()
                .FirstOrDefault(c =>
                    normalize(c.ColumnName) == normalize(columnName));

            return col == null ? null : row[col]?.ToString();
        }

        private static decimal? GetDecimal(DataRow row, string columnName)
        {
            var val = GetValue(row, columnName);
            if (val == null) return null;

            if (val is decimal dec)
                return dec;

            if (val is double d)
                return Convert.ToDecimal(d);

            if (decimal.TryParse(val.ToString(), out var result))
                return result;

            return null;
        }

        private static DateTime? GetDate(DataRow row, string columnName)
        {
            var val = GetValue(row, columnName);
            if (val == null) return null;

            if (val is DateTime dt)
                return dt;

            if (val is double d)
                return DateTime.FromOADate(d);

            if (DateTime.TryParse(val.ToString(), out var result))
                return result;

            return null;
        }

        private static object? GetValue(DataRow row, string columnName)
        {
            string normalize(string s) => s.Trim().Replace(" ", "").ToLower();

            var col = row.Table.Columns
                .Cast<DataColumn>()
                .FirstOrDefault(c =>
                    normalize(c.ColumnName) == normalize(columnName));

            return col == null || row.IsNull(col) ? null : row[col];
        }
        #endregion

    }
}