using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.Invoices.TaxInvoice;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace ARSystem.Application.Services.Modules.FIN.ARD.Invoices.TaxInvoice
{
    public class TaxInvoiceApprovalExcelService : ITaxInvoiceApprovalExcelService
    {
        private readonly IvwARDTaxInvoiceApprovalService _vwARDTaxInvoiceApprovalService;

        public TaxInvoiceApprovalExcelService(IvwARDTaxInvoiceApprovalService vwARDTaxInvoiceApprovalService)
        {
            _vwARDTaxInvoiceApprovalService = vwARDTaxInvoiceApprovalService;
        }

        public async Task<MemoryStream> ExportExcelAsync(dtTaxInvoice filter)
        {
            var customFilter = BuildCustomFilter(filter);

            var data = await _vwARDTaxInvoiceApprovalService.GetListAsync(customFilter);

            var dt = MapToDataTable(data);

            var stream = new MemoryStream();
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, "TaxInvoiceApproval");
                workbook.SaveAs(stream);
            }
            stream.Position = 0;
            return stream;
        }

        private Expression<Func<vwARDTaxInvoiceApproval, bool>> BuildCustomFilter(dtTaxInvoice req)
        {
            Expression<Func<vwARDTaxInvoiceApproval, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
                customFilter = _vwARDTaxInvoiceApprovalService.CombineFiltersHelper(customFilter, f => f.InvoiceNumber == req.InvoiceNumber)!;
            if (!string.IsNullOrWhiteSpace(req.TaxInvoiceNumber))
                customFilter = _vwARDTaxInvoiceApprovalService.CombineFiltersHelper(customFilter, f => f.TaxInvoiceNumber == req.TaxInvoiceNumber)!;
            return customFilter;
        }

        private DataTable MapToDataTable(IEnumerable<vwARDTaxInvoiceApproval> data)
        {
            var dt = new DataTable();
            var columnMappings = new Dictionary<string, string>
            {
                { "InvoiceNumber", "Invoice Number" },
                { "TaxInvoiceNumber", "Tax Invoice Number" },
                { "TaxInvoiceNumberNew", "New Tax Invoice Number" },
                { "TaxInvoiceDate", "Tax Invoice Date" },
                { "Remarks", "Remarks" },
                { "ModifyBy", "Request by" },
                { "ModifyDate", "Request Date" }
            };

            foreach (var col in columnMappings)
                dt.Columns.Add(col.Value);

            foreach (var item in data)
            {
                var row = dt.NewRow();
                foreach (var col in columnMappings)
                {
                    var prop = typeof(vwARDTaxInvoiceApproval).GetProperty(col.Key);
                    row[col.Value] = prop?.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
