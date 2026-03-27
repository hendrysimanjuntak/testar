using DinkToPdf.Contracts;
using DinkToPdf;

namespace ARSystem.Web.Services.DocumentService
{
    public class PdfService : IPdfService
    {
        private readonly IConverter _converter;
        public PdfService(IConverter converter)
        {
            _converter = converter;
        }

        public byte[] GeneratePdf(string html, GlobalSettings globalSettings = null, ObjectSettings objectSettings = null)
        {
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
            },
                Objects = { 
                    objectSettings ??
                new ObjectSettings() {
                    HtmlContent = html,
                    WebSettings = { DefaultEncoding = "utf-8" }
                }
            }
            };

            if (globalSettings != null)
                doc.GlobalSettings = globalSettings;

            return _converter.Convert(doc);
        }
    }
}
