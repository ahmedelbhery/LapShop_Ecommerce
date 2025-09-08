using LapShop.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LapShop.Areas.Admin.Controllers
{
    [Area("admin")] //to open area => in folder Admin
    public class HomeController : Controller
    {
        [Authorize(Roles = "Admin")]
        [Authorization]
        public IActionResult Index()
        {
            return View();
        }
    }
}
