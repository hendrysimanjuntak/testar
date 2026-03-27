using SecureAccessServiceReference;

namespace ARSystem.Web.ViewModels
{
    public class RecursiveMenuViewModel
    {
        public IEnumerable<vwUserMenuNew> MenuItems { get; set; }
        public List<vwUserMenuNew> AllMenuItems { get; set; }
        public string CurrentPath { get; set; }
    }
}
