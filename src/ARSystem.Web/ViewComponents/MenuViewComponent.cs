using Microsoft.AspNetCore.Mvc;
using SecureAccessServiceReference;
using System.Text.Json;

namespace ARSystem.Web.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // 1. Ambil data menu dari Session
            var menuDataJson = HttpContext.Session.GetString("UserMenu");
            List<vwUserMenuNew> allMenuItems = string.IsNullOrEmpty(menuDataJson)
                ? new List<vwUserMenuNew>()
                : JsonSerializer.Deserialize<List<vwUserMenuNew>>(menuDataJson);

            // 2. Dapatkan path URL saat ini untuk menandai menu aktif
            string currentPath = Request.Path; // Contoh: /Apps/Invoices/View/Invoice-1

            // 3. Filter item menu level teratas (root)
            var topLevelItems = allMenuItems
                .Where(m => m.MenuParentID == null || m.MenuParentID == 0) // Sesuaikan jika root ID berbeda
                .OrderBy(m => m.Sort)
                .ToList();

            // 4. Kirim data ke View Component View
            ViewBag.AllMenuItems = allMenuItems; // Kirim semua item untuk pencarian children
            ViewBag.CurrentPath = currentPath;

            return View(topLevelItems); // Kirim hanya item level teratas ke view utama
        }
    }
}
