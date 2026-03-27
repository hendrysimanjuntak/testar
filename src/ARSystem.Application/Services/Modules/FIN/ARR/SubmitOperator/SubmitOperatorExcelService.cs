using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.ChecklistInvoice;
using ARSystem.Domain.Models.Datatables.FIN.SubmitOperator;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.SubmitOperator
{
    public class SubmitOperatorExcelService : ISubmitOperatorExcelService
    {
        private readonly IvwSubmitOperatorService _vwSubmitOperatorService;

        public SubmitOperatorExcelService(IvwSubmitOperatorService ivwSubmitOperatorService)
        {
            _vwSubmitOperatorService = ivwSubmitOperatorService;
        }

        public async Task<MemoryStream> ExportExcelSubmitOperator(dtSubmitOperator filter)
        {
            var customFileter = BuildCustomFilter(filter);

            var data = await _vwSubmitOperatorService.GetListAsync(customFileter);

            var dt = MapToDataTable(data);

            var stream = new MemoryStream();
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, "Checklist Invoice");
                workbook.SaveAs(stream);
            }
            stream.Position = 0;
            return stream;
        }

        private Expression<Func<vwSubmitOperator, bool>> BuildCustomFilter(dtSubmitOperator req)
        {
            Expression<Func<vwSubmitOperator, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(req.CompanyID))
            {
                customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                    customFilter, f => f.CompanyInvoiceID == req.CompanyID)!;
            }

            if (!string.IsNullOrWhiteSpace(req.CustomerID))
            {
                customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                    customFilter, f => f.CustomerInvoiceID == req.CustomerID)!;
            }

            if (req.StatusVerificationID.HasValue)
            {
                customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                    customFilter, f => f.VerificationStatusID == req.StatusVerificationID)!;
            }

            if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
            {
                customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                    customFilter, f => f.InvoiceNumber == req.InvoiceNumber)!;
            }

            if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                !string.IsNullOrWhiteSpace(req.EndDate))
            {
                var start = DateTime.Parse(req.StartDate);
                var end = DateTime.Parse(req.EndDate);

                customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                    customFilter,
                    f => f.ChecklistDateByARData >= start && f.CreatedDate <= end
                )!;
            }

            return customFilter;
        }

        private DataTable MapToDataTable(IEnumerable<vwSubmitOperator> data)
        {
            var dt = new DataTable();

            var columnMappings = new Dictionary<string, string>
            {
                { "VerificationStatus", "Status Verification" },
                { "InvoiceNumber", "Invoice Number" },
                { "InvoiceDate", "Invoice Date" },
                { "InvoiceNonRevenue", "Invoice Non Revenue" },
                { "TaxNumber", "Tax Invoice Number" },
                { "CompanyInvoice", "Company Invoice" },
                { "CustomerInvoice", "Customer Invoice" },
                { "TotalInvoice", "Total Invoice" },
                { "ChecklistDateByARData", "Checklist Date by AR Data" },
                { "ChecklistDateByARCollection", "Checklist Date by AR Collection" },
                { "Remarks", "Remarks" }
            };

            foreach (var col in columnMappings)
            {
                dt.Columns.Add(col.Value);
            }

            foreach (var item in data)
            {
                var row = dt.NewRow();

                foreach (var col in columnMappings)
                {
                    var prop = typeof(vwSubmitOperator).GetProperty(col.Key);

                    if (prop == null)
                    {
                        row[col.Value] = "";
                        continue;
                    }

                    var value = prop.GetValue(item);

                    switch (value)
                    {
                        case DateTime dtValue:
                            row[col.Value] = dtValue.ToString("yyyy-MM-dd");
                            break;

                        case decimal decValue:
                            row[col.Value] = decValue;
                            break;

                        case double dblValue:
                            row[col.Value] = dblValue;
                            break;

                        default:
                            row[col.Value] = value ?? "";
                            break;
                    }
                }

                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
