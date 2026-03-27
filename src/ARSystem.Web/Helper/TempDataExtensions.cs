using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Text.Json; // atau Newtonsoft.Json
namespace ARSystem.Web.Helper
{
    public static class TempDataExtensions
    {
        public static void Set<T>(this ITempDataDictionary tempData, string key, T value) where T : class
        {
            // Pastikan T bisa diserialisasi (WCF DataContracts biasanya bisa)
            tempData[key] = JsonSerializer.Serialize(value);
        }

        public static T? Get<T>(this ITempDataDictionary tempData, string key) where T : class
        {
            tempData.TryGetValue(key, out object? o);
            if (o is string jsonString)
            {
                try
                {
                    return JsonSerializer.Deserialize<T>(jsonString);
                }
                catch (JsonException ex)
                {
                    // Log error deserialisasi jika perlu
                    Console.WriteLine($"Error deserializing TempData key '{key}': {ex.Message}");
                    return null;
                }
            }
            return null;
        }
    }
}
