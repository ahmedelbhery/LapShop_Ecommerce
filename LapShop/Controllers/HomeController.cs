using LapShop.Controllers;
using LapShop.Models;
using LapShop.BL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LapShop.Controllers
{
    //public class VwItemoCategories
    //{
    //    public string? ItemName { get; set; }
    //    public string? CategoryName { get; set; }
    //}
    public class HomeController : Controller
    {
        IItems oClsItems;
        ISliders oSlider;
        ICategories oCategories;
        public HomeController(IItems item, ISliders slider, ICategories categories)
        {
            oClsItems = item;
            oSlider = slider;
            this.oCategories = categories;
        }
        public IActionResult Index()
        {
            VmHomePage vm = new VmHomePage();
            vm.lstAllItems = oClsItems.GetAllItemsData(null).Take(20).ToList();
            vm.lstRecommendedItems = oClsItems.GetAllItemsData(null).Skip(60).Take(10).ToList();
            vm.lstNewItems = oClsItems.GetAllItemsData(null).Skip(30).Take(15).ToList();
            vm.lstFreeDelivry = oClsItems.GetAllItemsData(null).Skip(80).Take(10).ToList();
            vm.lstSliders = oSlider.GetAll();
            vm.lstCategories = oCategories.GetAll().Take(4).ToList();

            return View(vm);
        }
    }
}




//var query = (from i in ctx.TbItems
//             join c in ctx.TboCategories on i.CategoryId equals c.CategoryId
//             where i.SalesPrice > 2000 && i.PurchasePrice > 0
//             select new VwItemoCategories()
//             {
//                 ItemName = i.ItemName,
//                 CategoryName = c.CategoryName
//             });

//var lstItem = query.ToList();

//var Items = ctx.TbItems.FromSqlRaw("select * from TbItems").ToList();
