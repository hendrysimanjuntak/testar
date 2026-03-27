using System.Data;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment
{
    public interface IARPaymentExcelReader
    {
        DataTable ReadExcelToDataTable(byte[] fileBytes);
    }
}