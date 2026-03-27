using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;


namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.RecurringBAPS.ReconcileInputTsel
{
    [Area("RevenueAssurance")]
    [SubArea("NewBAPS")]
    public class DataCorrectiveController : Controller
    {
        private readonly ApiModulesSettings _settings;
        public DataCorrectiveController(IOptions<ApiModulesSettings> options)
        {
            _settings = options.Value;
        }

        //public static class ActionTokens
        //{
        //    public const string Index = "a555c086-03ee-4b46-b01e-cb7c2f914c58";
        //}


        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/RevenueSystem/DataCorrective/Index.cshtml");
        }

        //        public async Task<IActionResult> DownloadTemplate()
        //        {
        //            try
        //            {
        //                var dt = new DataTable();

        //                // TABEL INPUT
        //                dt.Columns.Add("SONumber", typeof(string));
        //                dt.Columns.Add("RemarkAdjustment", typeof(string));
        //                dt.Columns.Add("AmountAdjustment", typeof(decimal));
        //                dt.Columns.Add("GenerateType", typeof(string));
        //                dt.Columns.Add("Remarks", typeof(string));

        //                // JEDA (2 kolom kosong)
        //                dt.Columns.Add("", typeof(string));
        //                dt.Columns.Add(" ", typeof(string));

        //                // TABEL REFERENSI
        //                dt.Columns.Add("Referensi RemarkAdjustment", typeof(string));
        //                dt.Columns.Add("Referensi GenerateType", typeof(string));

        //                var remarkList = new List<string>
        //{
        //    "New SLD",
        //    "SLD vs BAPS Invoice",
        //    "OverBlast",
        //    "Relokasi",
        //    "Accrue Overquota ISAT",
        //    "Cancel Discount",
        //    "Hold Accrue (New)",
        //    "Re-Aktif Hold Accrue",
        //    "Re-Stop Accrue",
        //    "Stop Accrue",
        //    "Sharing Revenue",
        //    "Temporary Free of Charges",
        //    "New Price (New)",
        //    "New Price (Renewal)",
        //    "Kurs",
        //    "Inflasi",
        //    "Diskon",
        //    "Diff ML & Inv",
        //    "Hold Accrue (Renewal)",
        //    "Dispute",
        //    "Diff Amount Period",
        //    "Correct Balance",
        //    "Length FO"
        //};

        //                var generateTypeList = new List<string>
        //{
        //    "One Time",
        //    "Recurring"
        //};

        //                // Baris contoh
        //                var row = dt.NewRow();
        //                row["SONumber"] = "0xxxxxxxxxxx1";
        //                row["RemarkAdjustment"] = "New SLD";
        //                row["AmountAdjustment"] = 1500000m;
        //                row["GenerateType"] = "Jika terdapat Remarks Adjusment Others, mohon untuk mengisi tipe adjustment sendiri";
        //                row["Remarks"] = "Remarks";
        //                row["Referensi RemarkAdjustment"] = remarkList[0];
        //                row["Referensi GenerateType"] = generateTypeList[0];

        //                dt.Rows.Add(row);

        //                // Isi referensi lainnya
        //                int max = Math.Max(remarkList.Count, generateTypeList.Count);

        //                for (int i = 1; i < max; i++)
        //                {
        //                    var refRow = dt.NewRow();

        //                    if (i < remarkList.Count)
        //                        refRow["Referensi RemarkAdjustment"] = remarkList[i];

        //                    if (i < generateTypeList.Count)
        //                        refRow["Referensi GenerateType"] = generateTypeList[i];

        //                    dt.Rows.Add(refRow);
        //                }

        //                await Common.ExportToExcel(
        //                    "TemplateUploadDataCorrective",
        //                    dt,
        //                    HttpContext
        //                );

        //                return new EmptyResult();
        //            }
        //            catch (Exception ex)
        //            {
        //                return BadRequest(new
        //                {
        //                    error = "Export Excel Failed",
        //                    details = ex.Message
        //                });
        //            }
        //        }


        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                // =========================
                // SHEET 1 : TEMPLATE
                // =========================
                var dtTemplate = new DataTable("Template");

                dtTemplate.Columns.Add("SONumber", typeof(string));
                dtTemplate.Columns.Add("RemarkAdjustment", typeof(string));
                dtTemplate.Columns.Add("AmountAdjustment", typeof(decimal));
                dtTemplate.Columns.Add("GenerateType", typeof(string));
                dtTemplate.Columns.Add("AdjustmentOthers", typeof(string));

                dtTemplate.Rows.Add(
                    "0xxxxxxxxxxx1",
                    "New SLD",
                    1500000m,
                    "Lihat di referensi Generate Type",
                    "Jika terdapat Remarks Adjusment Others, mohon untuk mengisi tipe adjustment sendiri"
                );

                // =========================
                // SHEET 2 : REFERENSI
                // =========================
                var dtReferensi = new DataTable("Referensi");

                dtReferensi.Columns.Add("RemarkAdjustment", typeof(string));
                dtReferensi.Columns.Add("GenerateType", typeof(string));
                dtReferensi.Columns.Add("Remark Adjusment One Time", typeof(string));
                dtReferensi.Columns.Add("Remark Adjusment Recurring", typeof(string));

                var remarkList = new List<string>
                {
                    "New SLD",
                    "SLD vs BAPS Invoice",
                    "OverBlast",
                    "Relokasi",
                    "Accrue Overquota ISAT",
                    "Cancel Discount"
                };

                var generateTypeList = new List<string>
                {
                    "One Time",
                    "Recurring"
                };

                var remarkAdjustment = new List<string>
                {
                    "Penyesuaian Balance Accrue",
                    "Penyesuaian Balance Unearned",
                    "Others"
                };

                var remarkAdjustment2 = new List<string>
                {
                    "New Price",
                    "Overblast",
                    "Inflasi",
                    "Dismantle"
                };

                int max = Math.Max(
                    Math.Max(remarkList.Count, generateTypeList.Count),
                    remarkAdjustment.Count
                );

                for (int i = 0; i < max; i++)
                {
                    var row = dtReferensi.NewRow();

                    if (i < remarkList.Count)
                        row["RemarkAdjustment"] = remarkList[i];

                    if (i < generateTypeList.Count)
                        row["GenerateType"] = generateTypeList[i];

                    if (i < remarkAdjustment.Count)
                        row["Remark Adjusment One Time"] = remarkAdjustment[i];

                    if (i < remarkAdjustment2.Count)
                        row["Remark Adjusment Recurring"] = remarkAdjustment2[i];

                    dtReferensi.Rows.Add(row);
                }

                // =========================
                // GABUNGKAN KE DATASET
                // =========================
                var ds = new DataSet();
                ds.Tables.Add(dtTemplate);
                ds.Tables.Add(dtReferensi);

                // RETURN FILE (RECOMMENDED)
                var bytes = Common.ExportToExcelMultiSheet(ds);

                return File(
                    bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "TemplateUploadDataCorrective.xlsx"
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Export Excel Failed",
                    details = ex.Message
                });
            }
        }
    }
}