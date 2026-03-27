
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ClosedXML.Excel;
using System.Data;
using System.IO;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring;
using DocumentFormat.OpenXml.Office2010.Excel;
using Scriban.Parsing;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.BillingMonitoring
{
    public class GridExcelService : IGridExcelService
    {
        private readonly IstgBAPSAssetSitesService _stgBillingMonitoringService;

        public GridExcelService(IstgBAPSAssetSitesService stgBillingMonitoringService)
        {
            _stgBillingMonitoringService = stgBillingMonitoringService;
        }

        public async Task<MemoryStream> ExportExcelAsync(dtBillingMonitoring filter)
        {
            var customFilter = BuildCustomFilter(filter);

            var data = await _stgBillingMonitoringService.GetListAsync(customFilter);

            var dt = MapToDataTable(data);

            var stream = new MemoryStream();
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, "BillingMonitoring");
                workbook.SaveAs(stream);
            }
            stream.Position = 0;
            return stream;
        }

        private Expression<Func<stgBAPSAssetSites, bool>> BuildCustomFilter(dtBillingMonitoring req)
        {
            Expression<Func<stgBAPSAssetSites, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(req.CompanyID))
                customFilter = _stgBillingMonitoringService.CombineFiltersHelper(customFilter, f => f.CompanyInvoiceID == req.CompanyID)!;
            if (!string.IsNullOrWhiteSpace(req.CustomerID))
                customFilter = _stgBillingMonitoringService.CombineFiltersHelper(customFilter, f => f.CustomerID == req.CustomerID)!;
            if (!string.IsNullOrWhiteSpace(req.ProductTypeID.ToString()))
                customFilter = _stgBillingMonitoringService.CombineFiltersHelper(customFilter, f => f.ProductTypeID == req.ProductTypeID)!;
            if (!string.IsNullOrWhiteSpace(req.RegionID.ToString()))
                customFilter = _stgBillingMonitoringService.CombineFiltersHelper(customFilter, f => f.RegionID == req.RegionID)!;
            if (!string.IsNullOrWhiteSpace(req.SONumber))
                customFilter = _stgBillingMonitoringService.CombineFiltersHelper(customFilter, f => f.SONumber == req.SONumber)!;
            return customFilter;
        }

        private DataTable MapToDataTable(IEnumerable<stgBAPSAssetSites> data)
        {
            var dt = new DataTable();
            var columnMappings = new Dictionary<string, string>
            {
                { "SONumber", "Sonumber" },
                { "SiteID", "Site ID TBG" },
                { "SiteName", "Site Name TBG" },
                { "CustomerSiteID", "Site ID Customer" },
                { "CustomerSiteName", "Site Name Customer" },
                { "ProductType", "Tenant Type" },
                { "STIPCategory", "STIP Category" },
                { "CompanyInvoice", "Company Invoice" },
                { "RegionName", "Region Name" },
                { "StatusRevenue", "Status Revenue" },
                { "StatusDevice", "Status Perangkat" },
                { "StatusSite", "Status Site" },
                { "LeaseStartDate", "Start Lease Date" },
                { "LeaseEndDate", "End Lease Date" },
                { "LastInvoicePeriodStart", "Start Date Period Last Invoice" },
                { "LastInvoicePeriodEnd", "End Date Period Last Invoice" },
            };

            foreach (var col in columnMappings)
                dt.Columns.Add(col.Value);

            foreach (var item in data)
            {
                var row = dt.NewRow();
                foreach (var col in columnMappings)
                {
                    var prop = typeof(stgBAPSAssetSites).GetProperty(col.Key);
                    row[col.Value] = prop?.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
