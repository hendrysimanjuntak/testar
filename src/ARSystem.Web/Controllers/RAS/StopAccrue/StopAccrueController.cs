using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Controllers.RAS.StopAccrue
{
    public class StopAccrueController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/RAS/StopAccrue/Index.cshtml");
        }
        public IActionResult Request()
        {
            return View("~/Views/RAS/StopAccrue/Request.cshtml");
        }
        public IActionResult Update()
        {
            return View();
        }
        public IActionResult Detail(string ID)
        {
            return View();
        }
        public IActionResult Approval(string ID)
        {
            return View(); // Pakai partial View Detail _Details
        }
        public IActionResult MasterThreshold()
        {
            return View("~/Views/RAS/StopAccrue/MasterThreshold.cshtml");
        }
        public IActionResult TemplateUploadAmount()
        {
            //var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "templates", "template.xlsx");
            var filePath = @"E:\Ali Irvan\Template\UploadAmountAccrueTemplate.xlsx";

            if (!System.IO.File.Exists(filePath))
                return NotFound("File template tidak ditemukan.");

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            var fileName = "UploadAmountAccrueTemplate.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
