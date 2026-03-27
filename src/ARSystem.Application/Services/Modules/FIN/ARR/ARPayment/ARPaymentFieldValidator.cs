using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentFieldValidator
    {
        public ValidationResult ValidatePaidDate(object paidDateObj)
        {
            if (paidDateObj == null || paidDateObj == DBNull.Value)
                return ValidationResult.Invalid("Paid Date is required");

            var paidDateStr = ARPaymentStringHelper.CleanString(paidDateObj.ToString());

            if (string.IsNullOrWhiteSpace(paidDateStr))
                return ValidationResult.Invalid("Paid Date is required");

            // 1. Validasi FORMAT STRING yyyy-MM-dd
            if (!Regex.IsMatch(paidDateStr, @"^\d{4}-\d{2}-\d{2}$"))
                return ValidationResult.Invalid("Invalid Paid Date format. Required format: yyyy-MM-dd");

            // 2. Validasi VALUE tanggal (contoh: 30 Feb, dsb)
            if (!DateTime.TryParseExact(
                    paidDateStr,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _))
            {
                return ValidationResult.Invalid("Invalid Paid Date value");
            }

            return ValidationResult.Valid();
        }

        public ValidationResult ValidateNumericFields(DataRow row)
        {
            string[] numericColumns =
            {
                "PaidAmount",
                "Rounding",
                "WAPU",
                "RTGS",
                "Penalty",
                //"PPNisExpired"
            };

            foreach (var column in numericColumns)
            {
                if (IsInvalidDecimal(row, column))
                {
                    return ValidationResult.Invalid(
                        $"Invalid amount format in column [{column}]. " +
                        "Please use comma for thousands and two decimal places! (e.g. 1,000,000.00)"
                    );
                }
            }

            return ValidationResult.Valid();
        }

        public ValidationResult ValidatePPNIsExpired(DataRow row)
        {
            var valStr = ARPaymentStringHelper.CleanString(row["PPNisExpired"]?.ToString());

            if (string.IsNullOrEmpty(valStr))
                return ValidationResult.Valid();

            if (!int.TryParse(valStr, out var value) || (value != 0 && value != 1))
            {
                return ValidationResult.Invalid(
                    "Invalid Column PPN is Expired. Only 0 or 1 are allowed"
                );
            }

            return ValidationResult.Valid();
        }


        public ValidationResult ValidatePPHType(DataRow row)
        {
            var pphStr = ARPaymentStringHelper.CleanString(row["PPHType"]?.ToString());

            if (!int.TryParse(pphStr, out int pphValue) ||
                (pphValue != 0 && pphValue != 2 && pphValue != 10))
            {
                return ValidationResult.Invalid("Invalid PPH Type (%). Allowed values: 0, 2, 10");
            }

            return ValidationResult.Valid();
        }

        private bool IsInvalidDecimal(DataRow row, string columnName)
        {
            var val = ARPaymentStringHelper.CleanString(row[columnName]?.ToString());

            if (string.IsNullOrEmpty(val))
                return false;

            if (!decimal.TryParse(
                    val,
                    NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out _))
            {
                return true;
            }

            var regex = new Regex(@"^\d{1,3}(,\d{3})*\.\d{2}$");

            return !regex.IsMatch(val);
        }

    }

    public class ValidationResult
    {
        public bool IsValid { get; }
        public string Message { get; }

        private ValidationResult(bool isValid, string message)
        {
            IsValid = isValid;
            Message = message;
        }

        public static ValidationResult Valid()
            => new(true, string.Empty);

        public static ValidationResult Invalid(string message)
            => new(false, message);
    }


}
