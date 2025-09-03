using Microsoft.AspNetCore.Mvc;

namespace IdentityChatMailDay.ViewComponents
{
    public class _SideBar : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
