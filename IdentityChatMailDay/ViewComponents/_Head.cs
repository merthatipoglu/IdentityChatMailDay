using Microsoft.AspNetCore.Mvc;

namespace IdentityChatMailDay.ViewComponents
{
    public class _Head : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
