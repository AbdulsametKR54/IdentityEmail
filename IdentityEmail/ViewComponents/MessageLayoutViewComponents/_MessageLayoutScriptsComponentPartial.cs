using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutScriptsComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
