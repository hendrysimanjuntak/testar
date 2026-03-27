
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ClosedXML.Excel;
using System.Data;
using System.IO;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.BillingMonitoring
{
    public class GridCommercialExcelService : IGridCommerciaExcelService
    {
        private readonly IvwRABillingMonitoringCommercialInfoService _billingMonitoringCommercialInfoService;

        public GridCommercialExcelService(IvwRABillingMonitoringCommercialInfoService billingMonitoringCommercialInfoService)
        {
            _billingMonitoringCommercialInfoService = billingMonitoringCommercialInfoService;
        }

        public async Task<MemoryStream> ExportExcelAsync(dtBillingMonitoring filter)
        {
            var customFilter = BuildCustomFilter(filter);

            var data = await _billingMonitoringCommercialInfoService.GetListAsync(customFilter);

            var dt = MapToDataTable(data);

            var stream = new MemoryStream();
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, "BillingMonitoringCommercial");
                workbook.SaveAs(stream);
            }
            stream.Position = 0;
            return stream;
        }

        private Expression<Func<vwRABillingMonitoringCommercialInfo, bool>> BuildCustomFilter(dtBillingMonitoring req)
        {
            Expression<Func<vwRABillingMonitoringCommercialInfo, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(req.BAPSID.ToString()))
                customFilter = _billingMonitoringCommercialInfoService.CombineFiltersHelper(customFilter, f => f.BAPSID == req.BAPSID)!;
            if (!string.IsNullOrWhiteSpace(req.BAPSTypeID.ToString()))
                customFilter = _billingMonitoringCommercialInfoService.CombineFiltersHelper(customFilter, f => f.BAPSTypeID == req.BAPSTypeID)!;
            return customFilter;
        }

        private DataTable MapToDataTable(IEnumerable<vwRABillingMonitoringCommercialInfo> data)
        {
            var dt = new DataTable();
            var columnMappings = new Dictionary<string, string>
            {
                { "SONumber", "SO Number" },
                { "SiteID", "Site ID" },
                { "SiteName", "Site Name" },
                { "CustomerSiteID", "Site ID Customer" },
                { "CustomerSiteName", "Site Name Customer" },
                { "Company", "Company" },
                { "RegionName", "Region Name" },
                { "MLANumber", "MLA Number" },
                { "StartLeaseDate", "Start Lease Date" },
                { "EndLeaseDate", "End Lease Date" },
                { "SIRO", "SIRO" },
                { "Term", "Term" },
                { "PONumber", "PO Number" },
                { "PODate", "PO Date" },
                { "BAPSNumber", "BAPS Number" },
                { "BAPSDate", "BAPS Date" },
                { "BAPSType", "BAPS Type" },
                { "BaseLease", "Base Lease" },
                { "ServicePrice", "Service Price" },
                { "TotalProrate", "Total Prorate" },
                { "CompanyInvoice", "Company Invoice" },
                { "CompanyAsset", "Company Asset" },
                { "InvoiceStartDate", "Invoice Start Date" },
                { "InvoiceEndDate", "Invoice End Date" },
                { "BillingCycle", "Billing Cycle" },
                { "SubmitRTIDate", "Submit RTI Date" },
                { "FinanceConfirmDate", "Finance Confirm Date" },
                { "CreateInvoiceDate", "Create Invoice Date" },
                { "PostingInvoiceDate", "Posting Invoice Date" },
                { "InvoiceNumber", "Invoice Number" },
            };

            foreach (var col in columnMappings)
                dt.Columns.Add(col.Value);

            foreach (var item in data)
            {
                var row = dt.NewRow();
                foreach (var col in columnMappings)
                {
                    var prop = typeof(vwRABillingMonitoringCommercialInfo).GetProperty(col.Key);
                    row[col.Value] = prop?.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
