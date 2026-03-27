using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS;
using ClosedXML.Excel;
using System.Data;
using System.IO;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.CheckingDocument
{
    public class CheckingDocumentExcelService : ICheckingDocumentExcelService
    {
        private readonly IvwRANewCheckingDocumentService _checkingDocumentService;

        public CheckingDocumentExcelService(IvwRANewCheckingDocumentService checkingDocumentService)
        {
            _checkingDocumentService = checkingDocumentService;
        }

        public async Task<MemoryStream> ExportExcelAsync(dtGridFilterRequest filter)
        {
            var customFilter = BuildCustomFilter(filter);

            var data = await _checkingDocumentService.GetListAsync(customFilter);

            var dt = MapToDataTable(data);

            var stream = new MemoryStream();
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, "Checking Document");
                workbook.SaveAs(stream);
            }
            stream.Position = 0;
            return stream;
        }

        private Expression<Func<vwRANewCheckingDocument, bool>> BuildCustomFilter(dtGridFilterRequest req)
        {
            Expression<Func<vwRANewCheckingDocument, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(req.Customer))
                customFilter = _checkingDocumentService.CombineFiltersHelper(customFilter, f => f.Customer == req.Customer)!;
            if (!string.IsNullOrWhiteSpace(req.SONumber))
                customFilter = _checkingDocumentService.CombineFiltersHelper(customFilter, f => f.SONumber == req.SONumber)!;
            if (!string.IsNullOrWhiteSpace(req.SiteIDCompany))
                customFilter = _checkingDocumentService.CombineFiltersHelper(customFilter, f => f.SiteID == req.SiteIDCompany)!;
            if (!string.IsNullOrWhiteSpace(req.CompanyID))
                customFilter = _checkingDocumentService.CombineFiltersHelper(customFilter, f => f.CompanyID == req.CompanyID)!;
            if (!string.IsNullOrWhiteSpace(req.ProductType))
                customFilter = _checkingDocumentService.CombineFiltersHelper(customFilter, f => f.Product == req.ProductType)!;
            if (req.Status.HasValue)
                customFilter = _checkingDocumentService.CombineFiltersHelper(customFilter, f => f.ActivityID == req.Status.Value)!;

            return customFilter;
        }

        private DataTable MapToDataTable(IEnumerable<vwRANewCheckingDocument> data)
        {
            var dt = new DataTable();
            var columnMappings = new Dictionary<string, string>
            {
                { "Customer", "Customer" },
                { "SiteID", "Site ID" },
                { "SONumber", "SO Number" },
                { "CompanyID", "Company ID" },
                { "Product", "Product" },
                { "ActivityID", "Activity ID" },
                { "SiteName", "Site Name" },
                { "CustomerSiteID", "Customer Site ID" },
                { "SiteNameCustomer", "Site Name Customer" },
                { "SIRO", "SIRO" },
                { "STIPNumber", "STIP Number" },
                { "STIPCategory", "STIP Category" },
                { "MLANumber", "MLA Number" },
                { "MLADate", "MLA Date" },
                { "BAUKNumber", "BAUK Number" },
                { "BAUKDate", "BAUK Date" }
            };

            foreach (var col in columnMappings)
                dt.Columns.Add(col.Value);

            foreach (var item in data)
            {
                var row = dt.NewRow();
                foreach (var col in columnMappings)
                {
                    var prop = typeof(vwRANewCheckingDocument).GetProperty(col.Key);
                    row[col.Value] = prop?.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
