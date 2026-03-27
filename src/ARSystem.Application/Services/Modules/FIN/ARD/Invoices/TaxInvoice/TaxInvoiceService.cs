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
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARD.Invoices
{
	public class TaxInvoiceService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext
        , ImstARDTaxInvoiceColumnExcelService columnService
        , ItrxInvoiceService invoiceService
        , ItrxARDTaxInvoiceService taxInvoiceService) : ITaxInvoiceService
	{
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        private readonly ImstARDTaxInvoiceColumnExcelService _columnService = columnService;
        private readonly ItrxInvoiceService _invoiceService = invoiceService;
        private readonly ItrxARDTaxInvoiceService _taxInvoiceService = taxInvoiceService;

        public async Task<ExcelProgressDto> GetColumnProgressAsync(vmTaxInvoice param)
        {
            try
            {
                var masterColumns = await pGetListColumnDynamic();
                var result = await ValidateExcelData(masterColumns, param);

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<vmTaxInvoice> Create(vmTaxInvoice param)
        {
            using var uow = unitOfWorkFactory.Create();
            var dataUpload = new vmTaxInvoice();

            try
            {
                await uow.BeginTransactionAsync();
                var dataTableExcel = pGenerateExcelData(param);
                var requestNumber = await GenerateRequestNumberAsync();

                /// TRXHEADER
                var taxInvoice = new List<trxARDTaxInvoice>();
                foreach (DataRow row in dataTableExcel.Rows)
                {
                    var entity = pMappingARDTaxInvoice(row, requestNumber);
                    taxInvoice.Add(entity);
                }
                await serviceProvider.GetRequiredService<ItrxARDTaxInvoiceService>().AddBulkAsync(uow, taxInvoice);
                uow.SaveChangesAsync();

                /// LOG TRXTAXINVOICE
                var logInvoice = new List<logARDTaxInvoice>();
                foreach (trxARDTaxInvoice trx in taxInvoice)
                {
                    var entity = pMappingLogARDTaxInvoice(trx);
                    logInvoice.Add(entity);
                }
                await serviceProvider.GetRequiredService<IlogARDTaxInvoiceService>().AddBulkAsync(uow, logInvoice);
                uow.SaveChangesAsync();

                ///LOG APROVAL
                var logApproval = new List<logARDTaxInvoiceApproval>();
                foreach (trxARDTaxInvoice trx in taxInvoice)
                {
                    var entity = pMappingLogARDTaxInvoiceApproval(trx.ID, trx.RequestNumber, (int)TaxInvoiceStatus.TaxCreated, LogDecision.Submit, LogMessage.Submit);
                    logApproval.Add(entity);
                }
                await serviceProvider.GetRequiredService<IlogARDTaxInvoiceApprovalService>().AddBulkAsync(uow, logApproval);
                uow.SaveChangesAsync();

                dataUpload.totalRowExcel = pGenerateExcelTotalRowCount(param);

                await uow.CommitAsync();
                return dataUpload;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }

        #region Private
        private async Task<List<mstARDTaxInvoiceColumnExcel>> pGetListColumnDynamic()
        {
            Expression<Func<mstARDTaxInvoiceColumnExcel, bool>> customFilter = f => true;
            customFilter = _columnService.CombineFiltersHelper(customFilter, f => f.IsActive == true)!;
            customFilter = _columnService.CombineFiltersHelper(customFilter, f => f.IsUpload == true)!;

            var columnsList = await _columnService.GetListAsync(filter: customFilter, orderBy: o => o.OrderBy(o => o.SortOrder)).ConfigureAwait(false);

            return (List<mstARDTaxInvoiceColumnExcel>)columnsList;
        }

        private async Task<List<string>> pGetListInvoiceNumber(List<string> invoiceNumberList)
        {
            Expression<Func<trxInvoice, bool>> filter = f => invoiceNumberList.Contains(f.InvoiceNumber);
            var invoicesFoundInDb = await _invoiceService.GetListAsync(filter: filter).ConfigureAwait(false);

            var invoiceNumbersFound = invoicesFoundInDb.Select(x => x.InvoiceNumber).ToHashSet();
            var invoiceNumbersNotFound = invoiceNumberList.Where(x => !invoiceNumbersFound.Contains(x)).ToList();
            return invoiceNumbersNotFound;
        }

        private async Task<List<string>> pGetListInvoiceNumberExist(List<string> invoiceNumberList)
        {
            Expression<Func<trxARDTaxInvoice, bool>> customFilter = f => true;
            customFilter = _taxInvoiceService.CombineFiltersHelper(customFilter, f => invoiceNumberList.Contains(f.InvoiceNumber))!;

            var invoiceList = await _taxInvoiceService.GetListAsync(filter: customFilter).ConfigureAwait(false);
            invoiceNumberList = invoiceList.Select(x => x.InvoiceNumber).ToList();
            return invoiceNumberList;
        }

        private async Task<List<string>> pGetListTaxInvoiceNumber(List<string> taxInvoiceNumberList)
        {
            Expression<Func<trxARDTaxInvoice, bool>> customFilter = f => true;
            customFilter = _taxInvoiceService.CombineFiltersHelper(customFilter, f => taxInvoiceNumberList.Contains(f.TaxInvoiceNumber))!;

            var invoiceList = await _taxInvoiceService.GetListAsync(filter: customFilter).ConfigureAwait(false);
            taxInvoiceNumberList = invoiceList.Select(x => x.InvoiceNumber).ToList();
            return taxInvoiceNumberList;
        }

        private async Task<ExcelProgressDto> ValidateExcelData(List<mstARDTaxInvoiceColumnExcel> masterColumns, vmTaxInvoice param)
        {
            using var workbook = new XLWorkbook(param.FilePath);
            var worksheet = workbook.Worksheet(1);

            //get header excel
            var excelHeaders = worksheet.Row(1).CellsUsed().Select((c, i) => new
            {
                Header = c.GetString().Trim(),
                Index = i + 1
            }).ToList();

            var comparer = StringComparer.OrdinalIgnoreCase;

            var result = new ExcelProgressDto
            {
                TotalMasterColumn = masterColumns.Count()
            };

            result.Percentage = 0;
            result.FilledColumn = 0;

            int totalRow = worksheet.LastRowUsed().RowNumber() - 1;
            if (totalRow > 0)
            {
                foreach (var master in masterColumns)
                {
                    var excelCol = excelHeaders.FirstOrDefault(x => comparer.Equals(x.Header, master.DisplayName));

                    //if header not exits
                    if (excelCol == null)
                    {
                        result.MissingColumns.Add(master.DisplayName);
                        continue;
                    }

                    // check all column data (at least row > 1)

                    bool hasValue = Enumerable.Range(2, totalRow).All(r => !string.IsNullOrWhiteSpace(worksheet.Cell(r, excelCol.Index).GetString()));

                    if (hasValue)
                    {
                        result.FilledColumns.Add(master.DisplayName);
                    }
                    else
                    {
                        result.EmptyColumns.Add(master.DisplayName);
                    }
                }
                result.FilledColumn = result.FilledColumns.Count();

                // Calculate Progress Excel
                int totalColumn = masterColumns.Count;
                int totalCell = totalRow * totalColumn;
                int filledCell = 0;

                foreach (var master in masterColumns)
                {
                    var excelCol = excelHeaders.FirstOrDefault(x => comparer.Equals(x.Header, master.DisplayName));
                    if (excelCol == null) continue;

                    filledCell += Enumerable.Range(2, totalRow)
                        .Count(r => !string.IsNullOrWhiteSpace(worksheet.Cell(r, excelCol.Index).GetString()));
                }

                result.TotalCell = totalCell;
                result.FilledCell = filledCell;
                result.ProgressCell = totalCell == 0 ? 0 : Math.Round((decimal)filledCell / totalCell * 100, 2);

                // check Data Invoice Number
                var invoiceNumberColumn = excelHeaders.FirstOrDefault(x => comparer.Equals(x.Header, "Invoice Number"));
                if (invoiceNumberColumn != null)
                {
                    // check InvoiceNumber in trxInvoice
                    var invoiceNumberList = Enumerable.Range(2, totalRow).Select(r => worksheet.Cell(r, invoiceNumberColumn.Index).GetString().Trim()).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
                    var resultInvoiceNumberList = await pGetListInvoiceNumber(invoiceNumberList);
                    result.InvoiceNumber = resultInvoiceNumberList;

                    // Check InvoiceNumber in trxARDTaxInvoice
                    var resultInvoiceNumberExistList = await pGetListInvoiceNumberExist(invoiceNumberList);
                    result.InvoiceNumberExist = resultInvoiceNumberExistList;
                }

                // check Data Tax Invoice Number
                var taxInvoiceNumberColumn = excelHeaders.FirstOrDefault(x => comparer.Equals(x.Header, "Tax Invoice Number"));
                if (taxInvoiceNumberColumn != null)
                {
                    // check TaxInvoiceNumber in trxARDTaxInvoice
                    var taxInvoiceNumberList = Enumerable.Range(2, totalRow).Select(r => worksheet.Cell(r, taxInvoiceNumberColumn.Index).GetString().Trim()).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
                    var resultTaxInvoiceNumberList = await pGetListTaxInvoiceNumber(taxInvoiceNumberList);
                    result.TaxInvoiceNumber = resultTaxInvoiceNumberList;
                }

                // Calculate Progress Data
                decimal progressInvoice = 0;
                if (totalRow > 0)
                {
                    int invalidInvoiceNotFound = result.InvoiceNumber?.Count ?? 0;
                    int invalidInvoiceExist = result.InvoiceNumberExist?.Count ?? 0;
                    int invalidTaxInvoice = result.TaxInvoiceNumber?.Count ?? 0;

                    int validInvoice = Math.Max(0, totalRow - invalidInvoiceNotFound);
                    int validInvoiceExist = Math.Max(0, totalRow - invalidInvoiceExist);
                    int validTaxInvoice = Math.Max(0, totalRow - invalidTaxInvoice);

                    progressInvoice =
                        (
                        ((decimal)validInvoice / totalRow * 100) +
                        ((decimal)validInvoiceExist / totalRow * 100) +
                        ((decimal)validTaxInvoice / totalRow * 100)
                        ) / 3;
                }
                result.ProgressInvoice = Math.Round(progressInvoice, 2);

                // Progress Final Percentage
                result.FinalProgress = Math.Round((result.ProgressCell.GetValueOrDefault() + result.ProgressInvoice.GetValueOrDefault()) / 200 * 100,2);
                result.Percentage = result.FinalProgress;
            }

            return result;
        }

        private DataTable pGenerateExcelData(vmTaxInvoice param)
        {
            var stream = new MemoryStream();
            param.fileExcel.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            DataTable dt = new DataTable();

            // header
            foreach (var cell in worksheet.Row(1).CellsUsed())
            {
                dt.Columns.Add(cell.GetString().Trim());
            }

            // data
            int lastRow = worksheet.LastRowUsed().RowNumber();

            for (int row = 2; row <= lastRow; row++)
            {
                // skip row kosong
                if (worksheet.Row(row).CellsUsed().All(c => string.IsNullOrWhiteSpace(c.GetString())))
                    continue;

                var dr = dt.NewRow();

                for (int col = 1; col <= dt.Columns.Count; col++)
                {
                    dr[col - 1] = worksheet.Cell(row, col).GetValue<string>()?.Trim();
                }

                dt.Rows.Add(dr);
            }
            return dt;
        }

        private int pGenerateExcelTotalRowCount(vmTaxInvoice param)
        {
            var stream = new MemoryStream();
            param.fileExcel.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            int totalRow = worksheet
                            .Column(1)
                            .CellsUsed()
                            .Count() - 1; // exclude header
            return totalRow;
        }

        private async Task<string> GenerateRequestNumberAsync()
        {
            var documentCounterService = serviceProvider.GetRequiredService<IDocumentCounterService>();
            string monthRoman = pMonthRomawi(_dtNow.Month);

            var poContext = new Dictionary<DocumentCounterVariableKey, object>
            {
                { DocumentCounterVariableKey.MonthVRoman, monthRoman }
            };

            try
            {
                var poNumber = await documentCounterService.GenerateNumber(DocumentCounterType.CreateTaxInvoice, poContext);
                return poNumber;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private trxARDTaxInvoice pMappingARDTaxInvoice(DataRow row, string RequestNumber)
        {
            return new trxARDTaxInvoice
            {
                mstARDTaxInvoiceStatusID = (int)TaxInvoiceStatus.TaxCreated,
                RequestNumber = RequestNumber,
                RequestDate = _dtNow,
                Requestor = _user.EmployeeID,

                InvoiceNumber = GetString(row, "InvoiceNumber"),
                TaxInvoiceNumber = GetString(row, "TaxInvoiceNumber"),
                TaxInvoiceDate = GetDate(row, "TaxInvoiceDate").GetValueOrDefault(),

                MstCompanyGroupID = null,
                MstCompanyID = null,
                IsActive = true,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId,
            };
        }

        private logARDTaxInvoice pMappingLogARDTaxInvoice(trxARDTaxInvoice trx)
        {
            return new logARDTaxInvoice
            {
                trxARDTaxInvoiceID = trx.ID,
                mstARDTaxInvoiceStatusID = trx.mstARDTaxInvoiceStatusID,

                RequestNumber = trx.RequestNumber,
                RequestDate = trx.RequestDate,
                Requestor = trx.Requestor,

                InvoiceNumber = trx.InvoiceNumber,
                TaxInvoiceNumber = trx.TaxInvoiceNumber,
                TaxInvoiceDate = trx.TaxInvoiceDate,

                MstCompanyGroupID = trx.MstCompanyGroupID,
                MstCompanyID = trx.MstCompanyID,

                IsActive = trx.IsActive,

                CreatedBy = trx.CreatedBy,
                CreatedDate = _dtNow,
            };
        }

        private logARDTaxInvoiceApproval pMappingLogARDTaxInvoiceApproval(long trxARDTaxInvoiceID, string requestNumber, int status, string decision, string remarks)
        {
            return new logARDTaxInvoiceApproval
            {
                trxARDTaxInvoiceID = trxARDTaxInvoiceID,
                trxARDTaxInvoiceEditID = null,

                RequestNumber = requestNumber,
                mstARDTaxInvoiceStatusID = status,

                Decision = decision,
                Remarks = remarks,

                ActionBy = _user.EmployeeID,
                CreatedBy = _user.UserId,
                CreatedDate = _dtNow,
            };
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

        private string pMonthRomawi(int month)
        {
            string monthRowami = "";
            switch (month)
            {
                case 1:
                    monthRowami = "I"; break;
                case 2:
                    monthRowami = "II"; break;
                case 3:
                    monthRowami = "III"; break;
                case 4:
                    monthRowami = "IV"; break;
                case 5:
                    monthRowami = "V"; break;
                case 6:
                    monthRowami = "VI"; break;
                case 7:
                    monthRowami = "VII"; break;
                case 8:
                    monthRowami = "VIII"; break;
                case 9:
                    monthRowami = "IX"; break;
                case 10:
                    monthRowami = "X"; break;
                case 11:
                    monthRowami = "XI"; break;
                case 12:
                    monthRowami = "XII"; break;
            }
            return monthRowami;
        }
        #endregion

    }
}
