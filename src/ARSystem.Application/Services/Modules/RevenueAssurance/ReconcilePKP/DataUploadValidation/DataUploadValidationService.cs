using ARSystem.Application.DTOs.RevenueAssurance.Reconcile.DataUploadValidation;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.ReconcilePKP.DataUploadValidation;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.DataUploadValidation;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.ReconcilePKP.DataUploadValidation
{
    public class DataUploadValidationService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext
        , ImstRABulkTransactionDynamicColumnService dynamicColumnService
        , IvwRABulkTransactionValidationColumnService vwValidationColumnService
        , ItrxRABulkTransactionReconcilePKPService reconcilePKPService
        , IvwRABulkTransactionReconcilePKPInvoiceService reconcilePKPInvoiceService) : IDataUploadValidationService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        private readonly ImstRABulkTransactionDynamicColumnService _dynamicColumnService = dynamicColumnService;
        private readonly IvwRABulkTransactionValidationColumnService _vwValidationColumnService = vwValidationColumnService;
        private readonly ItrxRABulkTransactionReconcilePKPService _reconcilePKPService = reconcilePKPService;
        private readonly IvwRABulkTransactionReconcilePKPInvoiceService _reconcilePKPInvoiceService = reconcilePKPInvoiceService;

        public async Task<ExcelProgressDto> GetColumnProgressAsync(vmDataUploadValidation param)
        {
            try
            {
                var masterColumns = await pGetListColumnDynamic(param);
                var result = ValidateExcelData(masterColumns, param);

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<vmDataUploadValidation> Create(vmDataUploadValidation param)
        {
            using var uow = unitOfWorkFactory.Create();
            var dataUpload = new vmDataUploadValidation();

            try
            {
                await uow.BeginTransactionAsync();
                // Header
                var requestNumber = await pGenerateRequestNumberAsync();
                var headerData = pMappingBulkTransaction(param.ModuleID.GetValueOrDefault(), requestNumber, (int)StatusProcess.Enqueued);
                await serviceProvider.GetRequiredService<ItrxRABulkTransactionService>().AddAsync(uow, headerData);
                await uow.SaveChangesAsync();

                // Log Header
                var logHeaderData = pMappingLogBulkTransaction(headerData);
                await serviceProvider.GetRequiredService<IlogRABulkTransactionService>().AddAsync(uow, logHeaderData);
                await uow.SaveChangesAsync();

                // Reconcile PKP
                var reconcilePKPList = new List<trxRABulkTransactionReconcilePKP>();
                var tempValidationList = new List<vmDataUploadValidationError>();
                var tempValidationValueList = new List<vmDataUploadValidationErrorValue>();
                var dataTableExcel = pGenerateExcelData(param);
                var validationColumnList = await pGetValidationColumnData(param.ModuleID.GetValueOrDefault());
                param = pGetDataExistingInvoiceDateExcel(param, dataTableExcel);
                var existingInvoiceDateList = await pGetInvoiceDateExistingAsync(param.InvoiceDateMin.GetValueOrDefault(), param.InvoiceDateMax.GetValueOrDefault());
                var existingLastTermCustomerIDList = await pGetCustomerIDExistingAsync(dataTableExcel);
                var duplicateTracker = new HashSet<(string CustomerID, int Term)>();
                int excelRowNumber = 2;

                foreach (DataRow row in dataTableExcel.Rows)
                {
                    var customerID = pGetValue(row, "CustomerID")?.ToString();

                    var term = 1;
                    if (!string.IsNullOrEmpty(customerID) &&
                        existingLastTermCustomerIDList.TryGetValue(customerID, out var lastTerm))
                    {
                        term = lastTerm + 1;
                    }

                    //Reconcile PKP 
                    var entity = pMappingBulkTransactionReconcilePKP(row, (int)headerData.ID, term);
                    entity.ExcelRowNumber = excelRowNumber++;
                    reconcilePKPList.Add(entity);

                    //Validation Per Row
                    var validations = pMappingBulkTransactionValidationList((int)headerData.ID, row, validationColumnList, existingInvoiceDateList, entity.ExcelRowNumber, term, duplicateTracker);
                    tempValidationList.AddRange(validations.ValidationList);
                    tempValidationValueList.AddRange(validations.ValidationValueList);
                }
                await serviceProvider.GetRequiredService<ItrxRABulkTransactionReconcilePKPService>().AddBulkAsync(uow, reconcilePKPList);
                await uow.SaveChangesAsync();

                // Validation
                var validationList = new List<trxRABulkTransactionReconcilePKPValidation>();
                if (tempValidationList.Count() > 0)
                {
                    foreach (var validation in tempValidationList)
                    {
                        var rec = reconcilePKPList.First(r => r.ExcelRowNumber == validation.ExcelRowNumber && r.trxRABulkTransactionID == validation.trxRABulkTransactionID);
                        validation.trxRABulkTransactionReconcilePKPID = rec.ID;
                        var validationMap = pMappingBulkTransactionValidation(validation);
                        validationList.Add(validationMap);
                    }
                    await serviceProvider.GetRequiredService<ItrxRABulkTransactionReconcilePKPValidationService>().AddBulkAsync(uow, validationList);

                    // update trxReconcilePKP Isvalid = false
                    var excelRowsWithError = tempValidationList.Select(v => v.ExcelRowNumber).Distinct().ToList();
                    var recPKPList = reconcilePKPList.Where(r => excelRowsWithError.Contains(r.ExcelRowNumber)).ToList();
                    foreach (var colRecPKP in recPKPList)
                    {
                        colRecPKP.IsValid = false;
                        colRecPKP.UpdatedBy = _user.UserId;
                        colRecPKP.UpdatedDate = _dtNow;
                    }
                    await serviceProvider.GetRequiredService<ItrxRABulkTransactionReconcilePKPService>().UpdateBulkAsync(uow, recPKPList);
                    await uow.SaveChangesAsync();
                }

                // Validation Value
                var validationValueList = new List<trxRABulkTransactionReconcilePKPValidationValue>();
                if (tempValidationValueList.Count() > 0)
                {
                    var reconcileDict = reconcilePKPList.ToDictionary(x => (x.ExcelRowNumber, x.trxRABulkTransactionID),x => x.ID);
                    var validationDict = validationList.ToDictionary(x => (x.trxRABulkTransactionReconcilePKPID, x.mstRABulkTransactionValidationID), x => x.ID);

                    foreach (var tempValue in tempValidationValueList)
                    {
                        var reconcile = reconcilePKPList.First(r => r.ExcelRowNumber == tempValue.ExcelRowNumber && r.trxRABulkTransactionID == tempValue.trxRABulkTransactionID);
                        var key = (reconcile.ID, tempValue.mstRABulkTransactionValidationID.GetValueOrDefault());

                        if (validationDict.TryGetValue(key, out var validationID))
                        {
                            tempValue.trxRABulkTransactionReconcilePKPValidationID = validationID;
                            var entity = pMappingBulkTransactionValidationValue(tempValue);
                            validationValueList.Add(entity);
                        }
                    }
                    await serviceProvider.GetRequiredService<ItrxRABulkTransactionReconcilePKPValidationValueService>().AddBulkAsync(uow, validationValueList);
                    await uow.SaveChangesAsync();
                }

                // Log Reconcile PKP
                var logReconcilePKPList = new List<logRABulkTransactionReconcilePKP>();
                foreach (trxRABulkTransactionReconcilePKP trx in reconcilePKPList)
                {
                    var entity = pMappinglogBulkTransactionReconcilePKP(trx);
                    logReconcilePKPList.Add(entity);
                }
                await serviceProvider.GetRequiredService<IlogRABulkTransactionReconcilePKPService>().AddBulkAsync(uow, logReconcilePKPList);

                //Log Validation
                var logValidationList = new List<logRABulkTransactionReconcilePKPValidation>();
                foreach (trxRABulkTransactionReconcilePKPValidation trx in validationList)
                {
                    var entity = pMappingLogBulkTransactionValidation(trx);
                    logValidationList.Add(entity);
                }
                await serviceProvider.GetRequiredService<IlogRABulkTransactionReconcilePKPValidationService>().AddBulkAsync(uow, logValidationList);

                //Log Validation Value
                var logValidationValueList = new List<logRABulkTransactionReconcilePKPValidationValue>();
                foreach (trxRABulkTransactionReconcilePKPValidationValue trx in validationValueList)
                {
                    var entity = pMappingLogBulkTransactionValidationValue(trx);
                    logValidationValueList.Add(entity);
                }
                await serviceProvider.GetRequiredService<IlogRABulkTransactionReconcilePKPValidationValueService>().AddBulkAsync(uow, logValidationValueList);

                dataUpload.totalRowExcel = reconcilePKPList.Count();

                // update trxHeader status Done
                headerData.mstRABulkTransactionStatusProcessID = (int)StatusProcess.Succeeded;
                headerData.UpdatedBy = _user.UserId;
                headerData.UpdatedDate = _dtNow;
                await serviceProvider.GetRequiredService<ItrxRABulkTransactionService>().UpdateAsync(uow, headerData);

                // Log Header status Done
                var logHeaderDataDone = pMappingLogBulkTransaction(headerData);
                await serviceProvider.GetRequiredService<IlogRABulkTransactionService>().AddAsync(uow, logHeaderDataDone);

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
        #region Excel
        private ExcelProgressDto ValidateExcelData(List<mstRABulkTransactionDynamicColumn> masterColumns, vmDataUploadValidation param)
        {
            using var workbook = new XLWorkbook(param.FilePath);
            var worksheet = workbook.Worksheet(1);

            // get header excel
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

            int filledCell = 0;

            // get data exclude header
            var dataRows = worksheet.RowsUsed().Where(r => r.RowNumber() > 1).ToList();

            // check data without highlight
            bool hasAnyDataRow = dataRows.Any(r => r.CellsUsed().Any(c => !string.IsNullOrWhiteSpace(c.GetValue<string>())));

            int totalDataRow = hasAnyDataRow ? dataRows.Count : 0;
            int totalCell = totalDataRow * result.TotalMasterColumn.GetValueOrDefault();

            foreach (var master in masterColumns)
            {
                var excelCol = excelHeaders.FirstOrDefault(x => comparer.Equals(x.Header, master.ColumnDisplayName));

                if (excelCol == null)
                {
                    result.MissingColumns.Add(master.ColumnDisplayName);
                    continue;
                }

                if (!hasAnyDataRow)
                {
                    result.EmptyColumns.Add(master.ColumnDisplayName);
                    continue;
                }

                filledCell += dataRows.Count(r => !string.IsNullOrWhiteSpace(r.Cell(excelCol.Index).GetValue<string>()));

                bool hasValue = dataRows.All(r =>
                {
                    var cell = r.Cell(excelCol.Index);
                    return !string.IsNullOrWhiteSpace(cell.GetValue<string>());
                });

                if (hasValue)
                {
                    result.FilledColumns.Add(master.ColumnDisplayName);
                }
                else
                {
                    result.EmptyColumns.Add(master.ColumnDisplayName);
                }
            }

            result.FilledColumn = result.FilledColumns.Count();
            result.Percentage = totalCell == 0 ? 0 : Math.Round((decimal)filledCell / totalCell * 100, 2);

            return result;
        }

        private DataTable pGenerateExcelData(vmDataUploadValidation param)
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
                // skip row not exist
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

        private vmDataUploadValidation pGetDataExistingInvoiceDateExcel(vmDataUploadValidation param, DataTable dataTableExcel)
        {
            DateTime? minStartInvoiceDate = null;
            DateTime? maxEndInvoiceDate = null;

            foreach (DataRow row in dataTableExcel.Rows)
            {
                if (DateTime.TryParse(pGetString(row, "StartInvoiceDate"), out var startDate))
                {
                    if (!minStartInvoiceDate.HasValue || startDate < minStartInvoiceDate.Value)
                        minStartInvoiceDate = startDate;
                }

                if (DateTime.TryParse(pGetString(row, "EndInvoiceDate"), out var endDate))
                {
                    if (!maxEndInvoiceDate.HasValue || endDate > maxEndInvoiceDate.Value)
                        maxEndInvoiceDate = endDate;
                }
            }

            param.InvoiceDateMin = minStartInvoiceDate;
            param.InvoiceDateMax = maxEndInvoiceDate;

            return param;
        }
        #endregion

        #region GetData
        private async Task<List<mstRABulkTransactionDynamicColumn>> pGetListColumnDynamic(vmDataUploadValidation param)
        {
            Expression<Func<mstRABulkTransactionDynamicColumn, bool>> customFilter = f => true;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter, f => f.mstRABulkTransactionModuleID == param.ModuleID.GetValueOrDefault())!;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter, f => f.IsActive == true)!;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter, f => f.IsUpload == true)!;

            var dynamicColumnsList = await _dynamicColumnService.GetListAsync(filter: customFilter, orderBy: o => o.OrderBy(o => o.SortOrder)).ConfigureAwait(false);

            return (List<mstRABulkTransactionDynamicColumn>)dynamicColumnsList;
        }

        private async Task<string> pGenerateRequestNumberAsync()
        {
            var month = pMonthRomawi(DateTime.Now.Month);
            var documentCounterService = serviceProvider.GetRequiredService<IDocumentCounterService>();
            var poContext = new Dictionary<DocumentCounterVariableKey, object>
            {
                { DocumentCounterVariableKey.MonthVRoman, month },
                { DocumentCounterVariableKey.ProductCode, ProductCode.ReconcilePKP },
                { DocumentCounterVariableKey.ModuleCode, ModuleCode.ReconcilePKP },
            };

            var poNumber = await documentCounterService.GenerateNumber(DocumentCounterType.CreateBulkTransaction, poContext);
            return poNumber;
        }

        private async Task<List<vwRABulkTransactionValidationColumn>> pGetValidationColumnData(int moduleID)
        {
            Expression<Func<vwRABulkTransactionValidationColumn, bool>> customFilter = f => true;
            customFilter = _vwValidationColumnService.CombineFiltersHelper(customFilter, f => f.ModuleID == moduleID)!;

            var validationColumnList = await _vwValidationColumnService.GetListAsync(filter: customFilter).ConfigureAwait(false);
            return (List<vwRABulkTransactionValidationColumn>)validationColumnList;
        }

        private async Task<List<vwRABulkTransactionReconcilePKPInvoice>> pGetInvoiceDateExistingAsync(DateTime minInvoiceDate, DateTime maxInvoiceDate)
        {
            var existingInvoicesList = await _reconcilePKPInvoiceService.GetListAsync(filter: f => f.StartInvoiceDate.Date <= maxInvoiceDate.Date && f.EndInvoiceDate.Date >= minInvoiceDate.Date).ConfigureAwait(false);
            return (List<vwRABulkTransactionReconcilePKPInvoice>)existingInvoicesList;
        }

        private async Task<Dictionary<string, int>> pGetCustomerIDExistingAsync(DataTable dataTableExcel)
        {
            var data = new Dictionary<string, int>();
            var customerIdList = dataTableExcel.AsEnumerable().Select(r => pGetValue(r, "CustomerID")?.ToString()).Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().ToList();

            if (!customerIdList.Any())
                return data;

            Expression<Func<vwRABulkTransactionReconcilePKPInvoice, bool>> customFilter = f => customerIdList.Contains(f.CustomerID);
            var result = await _reconcilePKPInvoiceService.GetListAsync(filter: customFilter).ConfigureAwait(false);

            data = result.GroupBy(x => x.CustomerID).ToDictionary(g => g.Key, g => g.Max(x => x.Term));
            return data;
        }
        #endregion

        #region Mapping
        private trxRABulkTransaction pMappingBulkTransaction(int moduleID, string requestNumber, int statusProcessID)
        {
            return new trxRABulkTransaction
            {
                RequestDate = _dtNow,
                RequestNumber = requestNumber,
                Requestor = _user.EmployeeID,
                DepartmentCode = _user.DepartmentCode,
                mstRABulkTransactionModuleID = moduleID,
                mstRABulkTransactionStatusProcessID = statusProcessID,
                MstCompanyGroupID = null,
                MstCompanyID = null,
                IsActive = true,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId,
            };
        }

        private logRABulkTransaction pMappingLogBulkTransaction(trxRABulkTransaction trx)
        {
            return new logRABulkTransaction
            {
                trxRABulkTransactionID = trx.ID,
                RequestNumber = trx.RequestNumber,
                RequestDate = trx.RequestDate,
                Requestor = trx.Requestor,
                DepartmentCode = trx.DepartmentCode,
                mstRABulkTransactionModuleID = trx.mstRABulkTransactionModuleID,
                mstRABulkTransactionStatusProcessID = trx.mstRABulkTransactionStatusProcessID,
                MstCompanyGroupID = trx.MstCompanyGroupID,
                MstCompanyID = trx.MstCompanyID,
                IsActive = true,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId,
                UpdatedDate = null,
                UpdatedBy = null
            };
        }

        private trxRABulkTransactionReconcilePKP pMappingBulkTransactionReconcilePKP(DataRow row, int trxHeaderID, int Term)
        {
            return new trxRABulkTransactionReconcilePKP
            {
                trxRABulkTransactionID = trxHeaderID,
                mstRABulkTransactionRowStatusProcessID = (int)RowStatusProcess.NotProcessed,
                CustomerID = pGetString(row, "CustomerID"),
                CustomerName = pGetString(row, "CustomerName"),
                SalesCode = pGetString(row, "SalesCode"),
                SNONT = pGetString(row, "SNONT"),
                FAT = pGetString(row, "FAT"),
                Installer = pGetString(row, "Installer"),
                Company = pGetString(row, "Company"),
                IKRAmount = pGetDecimal(row, "IKRAmount"),
                SharingRevenueAmount = pGetDecimal(row, "SharingRevenueAmount"),
                ActivationDate = pGetDate(row, "ActivationDate"),
                StartLeaseDate = pGetDate(row, "StartLeaseDate"),
                EndLeaseDate = pGetDate(row, "EndLeaseDate"),
                StartInvoiceDate = pGetDate(row, "StartInvoiceDate"),
                EndInvoiceDate = pGetDate(row, "EndInvoiceDate"),
                TotalAmount = pGetDecimal(row, "TotalAmount"),
                IsValid = true,
                Term = Term,
                IsActive = true,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId
            };
        }

        private logRABulkTransactionReconcilePKP pMappinglogBulkTransactionReconcilePKP(trxRABulkTransactionReconcilePKP trx)
        {
            return new logRABulkTransactionReconcilePKP
            {
                trxRABulkTransactionReconcilePKPID = trx.ID,
                trxRABulkTransactionID = trx.trxRABulkTransactionID,
                mstRABulkTransactionRowStatusProcessID = trx.mstRABulkTransactionRowStatusProcessID,
                CustomerID = trx.CustomerID,
                CustomerName = trx.CustomerName,
                SalesCode = trx.SalesCode,
                SNONT = trx.SNONT,
                FAT = trx.FAT,
                Installer = trx.Installer,
                Company = trx.Company,
                IKRAmount = trx.IKRAmount,
                SharingRevenueAmount = trx.SharingRevenueAmount,
                ActivationDate = trx.ActivationDate,
                StartLeaseDate = trx.StartLeaseDate,
                EndLeaseDate = trx.EndLeaseDate,
                StartInvoiceDate = trx.StartInvoiceDate,
                EndInvoiceDate = trx.EndInvoiceDate,
                TotalAmount = trx.TotalAmount,
                IsValid = trx.IsValid,
                IsActive = trx.IsActive,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId,
            };
        }

        private vmDataUploadValidation pMappingBulkTransactionValidationList(int trxHeaderID, DataRow row, List<vwRABulkTransactionValidationColumn> validationColumnList, List<vwRABulkTransactionReconcilePKPInvoice> existingInvoiceDateList, int rowNumber, int term, HashSet<(string CustomerID, int Term)> duplicateTracker)
        {
            var validation = new vmDataUploadValidation();

            var groupedValidations = validationColumnList.GroupBy(x => new
            {
                x.ValidationID,
                x.ValidationTypeName,
                x.ValidationDescription
            });

            foreach (var group in groupedValidations)
            {
                var validationType = group.Key.ValidationTypeName;

                switch (validationType)
                {
                    case ValidationType.FORMAT:
                        foreach (var col in group)
                        {
                            var value = pGetString(row, col.ColumnName);

                            if (!pValidateFormat(value, col.DataTypeName))
                            {
                                var displayValue = pErrorValue(value, col.DataTypeName);
                                validation.ValidationList.Add(pMappingBulkTransactionValidationTemp(trxHeaderID, rowNumber, col.ValidationID));
                                validation.ValidationValueList.Add(pMappingBulkTransactionValidationValueTemp(trxHeaderID, rowNumber, col.ValidationID, col.ColumnID.GetValueOrDefault(), displayValue));
                            }
                        }
                        break;
                    case ValidationType.COMPARE:
                        {
                            var columns = group.ToList();
                            var firstCol = columns[0];
                            var secondCol = columns[1];
                            var firstValue = pGetString(row, firstCol.ColumnName);
                            var secondValue = pGetString(row, secondCol.ColumnName);

                            if (!pValidateCompare(firstValue, secondValue))
                            {
                                var displayValueFirst = pErrorValue(firstValue, firstCol.DataTypeName);
                                var displayValueSecond = pErrorValue(secondValue, secondCol.DataTypeName);
                                validation.ValidationList.Add(pMappingBulkTransactionValidationTemp(trxHeaderID, rowNumber, firstCol.ValidationID));
                                validation.ValidationValueList.Add(pMappingBulkTransactionValidationValueTemp(trxHeaderID, rowNumber, firstCol.ValidationID, firstCol.ColumnID.GetValueOrDefault(), displayValueFirst));
                                validation.ValidationValueList.Add(pMappingBulkTransactionValidationValueTemp(trxHeaderID, rowNumber, secondCol.ValidationID, secondCol.ColumnID.GetValueOrDefault(), displayValueSecond));
                            }
                        }
                        break;
                    case ValidationType.EXIST:
                        {
                            var columns = group.ToList();
                            var startCol = columns[0];
                            var endCol = columns[1];
                            var startValue = pGetString(row, startCol.ColumnName);
                            var endValue = pGetString(row, endCol.ColumnName);

                            if (DateTime.TryParse(startValue, out var startDate) && DateTime.TryParse(endValue, out var endDate))
                            {
                                if (pIsExistInDB(startDate, endDate, existingInvoiceDateList))
                                {
                                    var displayValueStart = pErrorValue(startValue, startCol.DataTypeName);
                                    var displayValueEnd = pErrorValue(endValue, endCol.DataTypeName);
                                    validation.ValidationList.Add(pMappingBulkTransactionValidationTemp(trxHeaderID, rowNumber, startCol.ValidationID));
                                    validation.ValidationValueList.Add(pMappingBulkTransactionValidationValueTemp(trxHeaderID, rowNumber, startCol.ValidationID, startCol.ColumnID.GetValueOrDefault(), displayValueStart));
                                    validation.ValidationValueList.Add(pMappingBulkTransactionValidationValueTemp(trxHeaderID, rowNumber, endCol.ValidationID, endCol.ColumnID.GetValueOrDefault(), displayValueEnd));
                                }
                            }
                        }
                        break;
                    case ValidationType.DUPLICATE:
                        {
                            var columns = group.ToList();
                            var customerCol = columns.First(x => x.ColumnName == "CustomerID");
                            var termCol = columns.First(x => x.ColumnName == "Term");
                            var customerValue = pGetString(row, customerCol.ColumnName);
                            var termValue = term;
                            var key = (CustomerID: customerValue, Term: termValue);

                            if (!duplicateTracker.Add(key))
                            {
                                validation.ValidationList.Add(pMappingBulkTransactionValidationTemp(trxHeaderID, rowNumber, customerCol.ValidationID));
                                validation.ValidationValueList.Add(pMappingBulkTransactionValidationValueTemp(trxHeaderID, rowNumber, customerCol.ValidationID, customerCol.ColumnID.GetValueOrDefault(), customerValue));
                                validation.ValidationValueList.Add(pMappingBulkTransactionValidationValueTemp(trxHeaderID, rowNumber, termCol.ValidationID, termCol.ColumnID.GetValueOrDefault(), termValue.ToString()));
                            }
                        }
                        break;
                }
            }
            return validation;
        }

        private vmDataUploadValidationError pMappingBulkTransactionValidationTemp(int trxHeader, int excelRowNumber, int validationID)
        {
            return new vmDataUploadValidationError
            {
                trxRABulkTransactionID = trxHeader,
                ExcelRowNumber = excelRowNumber,
                mstRABulkTransactionValidationID = validationID,
            };
        }

        private vmDataUploadValidationErrorValue pMappingBulkTransactionValidationValueTemp(int trxHeader, int excelRowNumber, int validationID, int validationColumnID, string value)
        {
            return new vmDataUploadValidationErrorValue
            {
                trxRABulkTransactionID = trxHeader,
                ExcelRowNumber = excelRowNumber,
                mstRABulkTransactionValidationID = validationID,
                mstRABulkTransactionValidationColumnID = validationColumnID,
                ErrorValue = value,
            };
        }

        private trxRABulkTransactionReconcilePKPValidation pMappingBulkTransactionValidation(vmDataUploadValidationError validation)
        {
            return new trxRABulkTransactionReconcilePKPValidation
            {
                trxRABulkTransactionReconcilePKPID = validation.trxRABulkTransactionReconcilePKPID,
                mstRABulkTransactionValidationID = validation.mstRABulkTransactionValidationID.GetValueOrDefault(),
                IsActive = true,
                CreatedBy = _user.UserId,
                CreatedDate = _dtNow,
            };
        }

        private logRABulkTransactionReconcilePKPValidation pMappingLogBulkTransactionValidation(trxRABulkTransactionReconcilePKPValidation trx)
        {
            return new logRABulkTransactionReconcilePKPValidation
            {
                trxRABulkTransactionReconcilePKPValidationID = trx.ID,
                mstRABulkTransactionValidationID = trx.mstRABulkTransactionValidationID,
                IsActive = trx.IsActive,
                CreatedBy = trx.CreatedBy,
                CreatedDate = trx.CreatedDate,
                UpdatedBy = trx.UpdatedBy,
                UpdatedDate = trx.UpdatedDate
            };
        }

        private trxRABulkTransactionReconcilePKPValidationValue pMappingBulkTransactionValidationValue(vmDataUploadValidationErrorValue value)
        {
            return new trxRABulkTransactionReconcilePKPValidationValue
            {
                trxRABulkTransactionReconcilePKPValidationID = value.trxRABulkTransactionReconcilePKPValidationID.GetValueOrDefault(),
                mstRABulkTransactionValidationColumnID = value.mstRABulkTransactionValidationColumnID.GetValueOrDefault(),
                ErrorValue = value.ErrorValue,
                IsActive = true,
                CreatedBy = _user.UserId,
                CreatedDate = _dtNow,
            };
        }

        private logRABulkTransactionReconcilePKPValidationValue pMappingLogBulkTransactionValidationValue(trxRABulkTransactionReconcilePKPValidationValue trx)
        {
            return new logRABulkTransactionReconcilePKPValidationValue
            {
                trxRABulkTransactionReconcilePKPValidationValueID = trx.ID,
                trxRABulkTransactionReconcilePKPValidationID = trx.trxRABulkTransactionReconcilePKPValidationID,
                mstRABulkTransactionValidationColumnID = trx.mstRABulkTransactionValidationColumnID,
                ErrorValue = trx.ErrorValue,
                IsActive = true,
                CreatedBy = _user.UserId,
                CreatedDate = _dtNow,
            };
        }


        #endregion

        #region Helper
        private static object? pGetValue(DataRow row, string columnName)
        {
            string normalize(string s) => s.Trim().Replace(" ", "").ToLower();
            var col = row.Table.Columns.Cast<DataColumn>().FirstOrDefault(c => normalize(c.ColumnName) == normalize(columnName));

            return col == null || row.IsNull(col) ? null : row[col];
        }

        private static string? pGetString(DataRow row, string columnName)
        {
            string normalize(string s) => s.Trim().Replace(" ", "").ToLower();
            var col = row.Table.Columns.Cast<DataColumn>().FirstOrDefault(c => normalize(c.ColumnName) == normalize(columnName));

            return col == null ? null : row[col]?.ToString();
        }

        private static decimal pGetDecimal(DataRow row, string columnName)
        {
            decimal defaultDecimal = 0m;

            var val = pGetValue(row, columnName);

            if (val is decimal dec)
                return dec;

            if (val is double d)
                return Convert.ToDecimal(d);

            if (decimal.TryParse(val.ToString(), out var result))
                return result;

            return defaultDecimal;
        }

        private static DateTime pGetDate(DataRow row, string columnName)
        {
            DateTime pDefaultDate = new DateTime(1900, 1, 1);

            var val = pGetValue(row, columnName);

            if (val is DateTime dt)
                return dt;

            if (val is double d)
                return DateTime.FromOADate(d);

            if (DateTime.TryParse(val.ToString(), out var result))
                return result;

            return pDefaultDate;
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

        private bool pValidateFormat(string value, string type)
        {
            if (string.IsNullOrWhiteSpace(value))
                return true;

            value = value.Trim();

            switch (type?.ToUpper())
            {
                case ColumnDataType.STRING:
                    if (Regex.IsMatch(value, @"^\d+(\.\d+)?[eE][+-]?\d+$"))
                        return false;

                    return true;
                case ColumnDataType.NUMBER:
                    return decimal.TryParse(
                        value,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out _);

                case ColumnDataType.DATE:
                    string[] formats =
                    {
                        "dd-MM-yyyy",
                        "dd/MM/yyyy",
                        "yyyy-MM-dd",
                        "MM/dd/yyyy",
                        "MM/dd/yyyy hh:mm:ss tt",
                        "M/d/yyyy h:mm:ss tt",
                        "dd/MM/yyyy hh:mm:ss tt",
                        "dd-MM-yyyy hh:mm:ss tt",
                    };
                    return DateTime.TryParseExact(
                        value,
                        formats,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out _);

                default:
                    return true;
            }
        }

        private bool pValidateCompare(string left, string right)
        {
            if (!DateTime.TryParse(left, out var l)) return true;
            if (!DateTime.TryParse(right, out var r)) return true;

            return l <= r;
        }

        private bool pIsExistInDB(DateTime excelStartDate, DateTime excelEndDate, List<vwRABulkTransactionReconcilePKPInvoice> trxReconcileList)
        {
            bool IsExistDB = false;
            IsExistDB = trxReconcileList.Any(db => db.StartInvoiceDate <= excelEndDate && db.EndInvoiceDate >= excelStartDate);
            return IsExistDB;
        }

        private string pErrorValue(string value, string DataType )
        {
            var displayValue = value;

            if (DataType == "DATE" && DateTime.TryParse(value, out var dt))
                displayValue = dt.ToString("yyyy-MM-dd");
            else if (DataType == "NUMBER" && decimal.TryParse(value, out var dec))
                displayValue = dec.ToString(CultureInfo.InvariantCulture);

            return displayValue;
        }
        #endregion

        #endregion
    }
}
