using ARSystem.Domain.Enums;
namespace ARSystem.Application.Interfaces
{
    public interface IDocumentCounterService
    {
        Task<string> GenerateNumber(DocumentCounterType type, Dictionary<DocumentCounterVariableKey, object> context);
        Task<List<string>> GenerateBulkNumbersAsync(DocumentCounterType type, Dictionary<DocumentCounterVariableKey, object> context, int quantity);
    }
}
