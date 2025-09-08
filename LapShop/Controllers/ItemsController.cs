
using LapShop.BL;
using LapShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace LapShop.Controllers
{
    public class ItemsController : Controller
    {
        IItems oItem;
        IItemImages oItemImages;
        public ItemsController(IItems iItem, IItemImages itemImage)
        {
            oItem = iItem;
            oItemImages = itemImage;
        }
        public IActionResult ItemDetails(int id)
        {
            var item = oItem.GetItemId(id);
            VmItemDetails vm = new VmItemDetails();
            vm.Item = item;
            vm.lstRecommendedItems = oItem.GetRecommendedItems(id).Take(20).ToList();
            vm.lstItemImages = oItemImages.GetByItemId(id);
            return View(vm);
        }
        public IActionResult ItemList()
        {
            return View();
        }
    }
}
