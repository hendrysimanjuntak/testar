using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.ChecklistInvoice;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidation;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice
{
    public class ChecklistInvoiceExcelService : IChecklistInvoiceExcelService
    {
        private readonly IvwChecklistInvoiceService _vwChecklistInvoiceService;
        public ChecklistInvoiceExcelService(IvwChecklistInvoiceService ivwChecklistInvoiceService)
        {
            _vwChecklistInvoiceService = ivwChecklistInvoiceService;
        }

        public async Task<MemoryStream> ExportExcelCheclistInvoice(dtChecklistInvoice filter)
        {
            var customFileter = BuildCustomFilter(filter);

            var data = await _vwChecklistInvoiceService.GetListAsync(customFileter);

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

        private Expression<Func<vwChecklistInvoice, bool>> BuildCustomFilter(dtChecklistInvoice req)
        {
            Expression<Func<vwChecklistInvoice, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(req.CompanyId))
            {
                customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                    customFilter, f => f.CompanyInvoiceID == req.CompanyId)!;
            }

            if (!string.IsNullOrWhiteSpace(req.CustomerId))
            {
                customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                    customFilter, f => f.CustomerInvoiceID == req.CustomerId)!;
            }

            if (req.StatusVerificationID.HasValue)
            {
                customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                    customFilter, f => f.mstARActivityStatusID == req.StatusVerificationID)!;
            }

            if (req.InvoiceTermTypeID.HasValue)
            {
                customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                    customFilter, f => f.mstInvoiceTermTypeID == req.InvoiceTermTypeID)!;
            }

            if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
            {
                customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                    customFilter, f => f.InvoiceNumber == req.InvoiceNumber)!;
            }

            if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                !string.IsNullOrWhiteSpace(req.EndDate))
            {
                var start = DateTime.Parse(req.StartDate);
                var end = DateTime.Parse(req.EndDate);

                customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                    customFilter,
                    f => f.CreatedDate >= start && f.CreatedDate <= end
                )!;
            }

            return customFilter;
        }

        private DataTable MapToDataTable(IEnumerable<vwChecklistInvoice> data)
        {
            var dt = new DataTable();

            var columnMappings = new Dictionary<string, string>
            {
                { "VerificationStatus", "Status Verification" },
                { "InvoiceNumber", "Invoice Number" },
                { "InvoiceTemp", "Invoice Temp" },
                { "CreatedDate", "Invoice Date" },
                { "InvoiceTermType", "Invoice Term Type" },
                { "TaxNumber", "Tax Invoice Number" },
                { "CompanyInvoice", "Company Invoice" },
                { "CustomerInvoice", "Customer Invoice" },
                { "TotalAmount", "Total Invoice" },
                { "DiscountAmount", "Discount Amount" },
                { "PenaltyAmount", "Penalty Amount" },
                { "PpnAmount", "PPN Amount" },
                { "PostedBy", "Posted By" },
                { "PostedDate", "Posted Date" },
                { "ChecklistByARData", "Checklist Date by AR Data" },
                { "ChecklistByARCollection", "Checklist Date by AR Collection" },
                { "Remarks", "Remarks" },
                { "InvoiceNonRevenue", "Invoice Non Revenue" }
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
                    var prop = typeof(vwChecklistInvoice).GetProperty(col.Key);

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
