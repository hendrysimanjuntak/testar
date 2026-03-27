using ARSystem.Domain.Models.Datatables.FIN.SubmitOperator;


namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator
{
    public interface ISubmitOperatorExcelService
    {
        Task<MemoryStream> ExportExcelSubmitOperator(dtSubmitOperator filter);
    }
}
