using Microsoft.AspNetCore.Mvc;
using LapShop.BL;
using LapShop.Models;
using LapShop.Utility;
using Microsoft.AspNetCore.Authorization;

namespace LapShop.Areas.admin.Controllers
{
    [Authorize(Roles = "Admin,Data Entry")]
    [Area("admin")]
    public class ItemsController : Controller
    {
        public ItemsController(IItems item, ICategories category, IItemTypes itemType, IOs os)
        {
            clsItems = item;
            clsCategories = category;
            clsItemTypes = itemType;
            clsOs = os;
        }
        IItems clsItems;
        ICategories clsCategories;
        IItemTypes clsItemTypes;
        IOs clsOs;
        [AllowAnonymous]
        public IActionResult List()
        {
            ViewBag.lstCategories = clsCategories.GetAll();
            var items = clsItems.GetAllItemsData(null);
            return View(items);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int? itemId)
        {
            var item = new TbItem();
            ViewBag.lstCategories = clsCategories.GetAll();
            ViewBag.lstItemTypes = clsItemTypes.GetAll();
            ViewBag.lstOs = clsOs.GetAll();
            if (itemId != null)
            {
                item = clsItems.GetById(Convert.ToInt32(itemId));
            }

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TbItem item, List<IFormFile> Files)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", item);
            }

            item.ImageName = await Helper.UploadImage(Files, "Items");

            clsItems.Save(item);
            return RedirectToAction("List");
        }

        public IActionResult Delete(int itemId)
        {
            clsItems.Delete(itemId);

            return RedirectToAction("List");
        }

        public IActionResult Search(int id)
        {
            ViewBag.lstCategories = clsCategories.GetAll();
            var items = clsItems.GetAllItemsData(id);
            return View("List",items);
        }
    }
}
