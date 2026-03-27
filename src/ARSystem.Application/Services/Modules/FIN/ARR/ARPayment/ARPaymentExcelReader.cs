using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentExcelReader
    {
        public DataTable ReadExcelToDataTable(byte[] fileBytes)
        {
            var table = new DataTable();

            using var ms = new MemoryStream(fileBytes);
            using var wb = new XLWorkbook(ms);
            var ws = wb.Worksheet(1);

            var headerRow = ws.FirstRowUsed();
            var lastRow = ws.LastRowUsed().RowNumber();
            var lastColumn = headerRow.LastCellUsed().Address.ColumnNumber;

            CreateColumns(table, headerRow, lastColumn);
            PopulateRows(table, ws, headerRow, lastRow, lastColumn);
            MapExcelHeaders(table);

            return table;
        }

        private void CreateColumns(DataTable table, IXLRow headerRow, int lastColumn)
        {
            for (int col = 1; col <= lastColumn; col++)
            {
                table.Columns.Add(headerRow.Cell(col).GetString().Trim());
            }
        }

        private void PopulateRows(DataTable table, IXLWorksheet ws, IXLRow headerRow, int lastRow, int lastColumn)
        {
            for (int row = headerRow.RowNumber() + 1; row <= lastRow; row++)
            {
                var dataRow = table.NewRow();

                string invoiceNumber = ws.Cell(row, 1).GetFormattedString().Trim();
                if (string.IsNullOrEmpty(invoiceNumber))
                    continue;

                for (int col = 1; col <= lastColumn; col++)
                {
                    var cell = ws.Cell(row, col);
                    dataRow[col - 1] = GetCellValue(cell, headerRow.Cell(col).GetString().Trim());
                }

                table.Rows.Add(dataRow);
            }
        }

        private string GetCellValue(IXLCell cell, string headerName)
        {
            if (headerName.Equals("Paid Date", StringComparison.OrdinalIgnoreCase))
            {
                return cell.DataType == XLDataType.DateTime
                    ? cell.GetDateTime().ToString("yyyy-MM-dd")
                    : cell.GetFormattedString().Trim();
            }

            return cell.GetFormattedString().Trim();
        }

        private void MapExcelHeaders(DataTable table)
        {
            var columnMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Invoice Number", "InvoiceNumber" },
                { "Document Payment", "DocumentPayment" },
                { "Company Code", "CompanyCode" },
                { "Bank Account Number", "BankAccountNumber" },
                { "Paid Date", "PaidDate" },
                { "Paid Amount", "PaidAmount" },
                { "Rounding", "Rounding" },
                { "WAPU", "WAPU" },
                { "RTGS", "RTGS" },
                { "Penalty", "Penalty" },
                { "PPN is Expired", "PPNisExpired" },
                { "PPH Type (%)", "PPHType" }
            };

            foreach (var map in columnMap)
            {
                if (table.Columns.Contains(map.Key))
                {
                    table.Columns[map.Key].ColumnName = map.Value;
                }
            }
        }
    }
}
