using DinkToPdf;
using DinkToPdf.Contracts;

public class PdfHelper
{
    private readonly IConverter _converter;

    public PdfHelper(IConverter converter)
    {
        _converter = converter;
    }

    public byte[] GeneratePdfFromHtml(string html, GlobalSettings globalSettings = null, ObjectSettings objectSettings = null)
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