using ARSystem.Application.DTOs.Finance.ARD.Invoices.TaxInvoice;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Enums.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice;
using ARSystem.Infrastructure.Data;
using Castle.Core.Resource;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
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
	public class TaxInvoiceEditService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext, ItrxARDTaxInvoiceEditService trxEditService) : ITaxInvoiceEditService
	{
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        private readonly ItrxARDTaxInvoiceEditService _trxEditService = trxEditService;


        public async Task<trxARDTaxInvoiceEdit> Update(vmTaxInvoiceEdit param)
        {
            using var uow = unitOfWorkFactory.Create();
            var dataEdit = new trxARDTaxInvoiceEdit();

            try
            {
                await uow.BeginTransactionAsync();

                if (param.StatusApprovalID == (int)TaxInvoiceStatus.TaxCreated || param.StatusApprovalID == (int)TaxInvoiceStatus.TaxApproved)
                {
                    /// INSERT trxHeaderEdit
                    dataEdit = pMappingTaxInvoiceEdit(param);
                    await serviceProvider.GetRequiredService<ItrxARDTaxInvoiceEditService>().AddAsync(uow, dataEdit);
                    await uow.SaveChangesAsync();
                }
                else if (param.StatusApprovalID == (int)TaxInvoiceStatus.TaxRejected)
                {
                    /// UPDATE trxHeaderEdit
                    dataEdit = pMappingUpdateTaxInvoiceEdit(param);
                    await serviceProvider.GetRequiredService<ItrxARDTaxInvoiceEditService>().UpdateAsync(uow, dataEdit);
                    await uow.SaveChangesAsync();
                }
                /// logHeaderEdit
                var logEditMap = pMappingLogTaxInvoiceEdit(dataEdit);
                await serviceProvider.GetRequiredService<IlogARDTaxInvoiceEditService>().AddAsync(uow, logEditMap);

                ///LOG APROVAL
                var logApprovalMap = pMappingLogARDTaxInvoiceApproval(dataEdit.ID, dataEdit.trxARDTaxInvoiceID, dataEdit.RequestNumber, (int)TaxInvoiceStatus.WaitingApprovalDeptHead, LogDecision.Edit, LogMessage.Edit);
                await serviceProvider.GetRequiredService<IlogARDTaxInvoiceApprovalService>().AddAsync(uow, logApprovalMap);

                await uow.CommitAsync();
                return dataEdit;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }

        #region Private
        private trxARDTaxInvoiceEdit pMappingTaxInvoiceEdit(vmTaxInvoiceEdit param)
        {
            return new trxARDTaxInvoiceEdit
            {
                mstARDTaxInvoiceStatusID = (int)TaxInvoiceStatus.WaitingApprovalDeptHead,
                trxARDTaxInvoiceID = param.TaxInvoiceID.GetValueOrDefault(),
                RequestNumber = param.RequestNumber,
                EditRequestDate = _dtNow,
                EditRequestor = _user.EmployeeID,
                InvoiceNumber = param.InvoiceNumber,
                TaxInvoiceNumber = param.TaxInvoiceNumber,
                TaxInvoiceDate = pToSqlDateTime(param.TaxInvoiceDateString),
                Remarks = param.Remarks,
                MstCompanyGroupID = null,
                MstCompanyID = null,
                IsActive = true,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId,
            };
        }

        private trxARDTaxInvoiceEdit pMappingUpdateTaxInvoiceEdit(vmTaxInvoiceEdit param)
        {
            return new trxARDTaxInvoiceEdit
            {
                ID = param.TaxInvoiceEditID.GetValueOrDefault(),
                mstARDTaxInvoiceStatusID = (int)TaxInvoiceStatus.WaitingApprovalDeptHead,
                trxARDTaxInvoiceID = param.TaxInvoiceID.GetValueOrDefault(),
                RequestNumber = param.RequestNumber,
                EditRequestDate = param.CreatedDate.GetValueOrDefault(),
                EditRequestor = param.CreatedBy,
                InvoiceNumber = param.InvoiceNumber,
                TaxInvoiceNumber = param.TaxInvoiceNumber,
                TaxInvoiceDate = pToSqlDateTime(param.TaxInvoiceDateString),
                Remarks = param.Remarks,
                MstCompanyGroupID = param.CompanyGroupID,
                MstCompanyID = param.CompanyID,
                IsActive = param.IsActive,
                CreatedDate = param.CreatedDate,
                CreatedBy = param.CreatedBy,
                UpdatedDate = _dtNow,
                UpdatedBy = _user.UserId,
            };
        }

        private logARDTaxInvoiceEdit pMappingLogTaxInvoiceEdit(trxARDTaxInvoiceEdit trx)
        {
            return new logARDTaxInvoiceEdit
            {
                trxARDTaxInvoiceEditID = trx.ID,
                trxARDTaxInvoiceID = trx.trxARDTaxInvoiceID,
                mstARDTaxInvoiceStatusID = trx.mstARDTaxInvoiceStatusID,
                RequestNumber = trx.RequestNumber,
                EditRequestDate = trx.EditRequestDate,
                EditRequestor = trx.EditRequestor,
                InvoiceNumber = trx.InvoiceNumber,
                TaxInvoiceNumber = trx.TaxInvoiceNumber,
                TaxInvoiceDate = trx.TaxInvoiceDate,
                Remarks = trx.Remarks,
                MstCompanyGroupID = null,
                MstCompanyID = null,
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
