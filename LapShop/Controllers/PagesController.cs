using LapShop.BL;
using Microsoft.AspNetCore.Mvc;

namespace LapShop.Controllers
{
    public class PagesController : Controller
    {
        IPages oClsPage;
        public PagesController(IPages page)
        {
            oClsPage = page;
        }
        public ActionResult Index(int pageId)
        {
            var page = oClsPage.GetById(pageId);
            return View(page);
        }
    }
}
