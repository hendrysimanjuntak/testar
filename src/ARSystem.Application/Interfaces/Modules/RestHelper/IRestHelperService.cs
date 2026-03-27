namespace ARSystem.Application.Interfaces.Modules.RestHelper
{
    public interface IRestHelperService
    {
        Task<T?> SendApiRequestAsync<T>(string baseApiUrl, string endpointPath);
        Task<List<T>?> SendPostApiRequestAsync<T>(string baseApiUrl, string endpointPath, object requestBody);
    }
}
