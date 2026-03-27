using System.ComponentModel;
using System.Reflection;

namespace ARSystem.Domain.Enums
{
    public enum DocumentCounterType
    {
        [Description("INV")]
        CreateInvoice,

        [Description("TAX")]
        CreateTaxInvoice,

        [Description("BT")]
        CreateBulkTransaction,

        [Description("RECPKP")]
        CreateReconcilePKP,
    }

    public enum DocumentCounterVariableKey
    {
        [Description("COMPANY")]
        CompanyCode,

        [Description("CUSTOMER")]
        CustomerID,

        [Description("MONTH")]
        MonthVRoman,

        [Description("PRODUCT")]
        ProductCode,

        [Description("MODULE")]
        ModuleCode,
    }

    public static class EnumExtensions
    {
        public static string GetDbCode(this System.Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());
            DescriptionAttribute[] attributes =
                (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            return attributes.Length > 0 ? attributes[0].Description : value.ToString();
        }
    }
}
