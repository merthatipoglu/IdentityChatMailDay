using Microsoft.AspNetCore.Mvc;

namespace IdentityChatMailDay.ViewComponents
{
    public class _Footer : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
