using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAUKReview;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public class BAPSValidationExcelService : IBAPSValidationExcelService
    {
        private readonly IvwRABAPSValidationService _bapsValidationService;
        public BAPSValidationExcelService(IvwRABAPSValidationService bapsValidationService)
        {
            _bapsValidationService = bapsValidationService;
        }

        public async Task<MemoryStream> ExportBAPSValidationExcel(dtGridBAPSValidation filter)
        {
            var customFileter = BuildCustomFilter(filter);

            var data = await _bapsValidationService.GetListAsync(customFileter);

            var dt = MapToDataTable(data);

            var stream = new MemoryStream();
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, "BAPS Validation");
                workbook.SaveAs(stream);
            }
            stream.Position = 0;
            return stream;

        }

        private Expression<Func<vwRABAPSValidation, bool>> BuildCustomFilter(dtGridBAPSValidation req)
        {
            Expression<Func<vwRABAPSValidation, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(req.Customer))
            {
                customFilter = _bapsValidationService.CombineFiltersHelper(
                    customFilter, f => f.Customer == req.Customer)!;
            }

            if (!string.IsNullOrWhiteSpace(req.SONumber))
            {
                customFilter = _bapsValidationService.CombineFiltersHelper(
                    customFilter, f => f.SONumber == req.SONumber)!;
            }

            if (!string.IsNullOrWhiteSpace(req.SiteIDCompany))
            {
                customFilter = _bapsValidationService.CombineFiltersHelper(
                    customFilter, f => f.SiteID == req.SiteIDCompany)!;
            }

            if (!string.IsNullOrWhiteSpace(req.CompanyAlias))
            {
                customFilter = _bapsValidationService.CombineFiltersHelper(
                    customFilter, f => f.CompanyAlias == req.CompanyAlias)!;
            }

            if (req.ProductType.HasValue)
            {
                customFilter = _bapsValidationService.CombineFiltersHelper(
                    customFilter, f => f.ProductID == req.ProductType)!;
            }

            if (req.BAPSTypeID.HasValue)
            {
                customFilter = _bapsValidationService.CombineFiltersHelper(
                    customFilter, f => f.BAPSTypeID == req.BAPSTypeID)!;
            }

            if (req.Status.HasValue)
            {
                customFilter = _bapsValidationService.CombineFiltersHelper(
                    customFilter, f => f.Status == req.Status)!;
            }

            return customFilter;
        }

        private DataTable MapToDataTable(IEnumerable<vwRABAPSValidation> data)
        {
            var dt = new DataTable();

            var columnMappings = new Dictionary<string, string>
            {
                { "SONumber", "SO Number" },
                { "Customer", "Customer" },
                { "SiteID", "Site ID" },
                { "SiteName", "Site Name" },
                { "SiteIDCustomer", "Site ID Customer" },
                { "SiteNameCustomer", "Site Name Customer" },
                { "CompanyAlias", "Company Alias" },
                { "CompanyName", "Company Name" },
                { "SIRO", "SIRO" },
                { "BAPSType", "BAPS Type" },
                { "STIPNumber", "STIP Number" },
                { "STIPCategory", "STIP Category" },
                { "Product", "Product" },
                { "MLADate", "MLA Date" },
                { "MLANumber", "MLA Number" },
                { "BAUKDate", "BAUK Date" },
                { "PONumber", "PO Number" },
                { "PODate", "PO Date" },
                { "CheckingDocumentDate", "Checking Document Date" }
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
                    var prop = typeof(vwRABAPSValidation).GetProperty(col.Key);

                    if (prop == null)
                    {
                        Console.WriteLine($"Property {col.Key} tidak ditemukan");
                        row[col.Value] = ""; 
                        continue;
                    }

                    var value = prop.GetValue(item);

                    if (value is DateTime dtValue)
                        row[col.Value] = dtValue.ToString("yyyy-MM-dd");
                    else
                        row[col.Value] = value?.ToString() ?? "";
                }

                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
