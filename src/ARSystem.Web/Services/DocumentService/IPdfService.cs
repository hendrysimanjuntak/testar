using DinkToPdf;

namespace ARSystem.Web.Services.DocumentService
{
    public interface IPdfService
    {
        byte[] GeneratePdf(string html, GlobalSettings globalSettings = null, ObjectSettings objectSettings = null);
    }
}
