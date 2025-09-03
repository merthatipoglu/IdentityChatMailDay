using Microsoft.AspNetCore.Mvc;

namespace IdentityChatMailDay.ViewComponents
{
    public class _Header : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
