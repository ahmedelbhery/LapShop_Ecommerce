using LapShop.Models;
using Microsoft.AspNetCore.Mvc;
using LapShop.BL;
using LapShop.Utility;
using Microsoft.AspNetCore.Authorization;

namespace LapShop.Areas.admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("admin")]
    public class CategoriesController : Controller
    {
        public CategoriesController(ICategories category)
        {
            clsCategories = category;
        }
        ICategories clsCategories;
        public IActionResult List()
        {
            return View(clsCategories.GetAll());
        }
        public IActionResult Edit(int? categoryId)
        {
            var category = new TbCategory();
            if (categoryId != null)
            {
                category = clsCategories.GetById(Convert.ToInt32(categoryId));
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TbCategory category, List<IFormFile> Files)
        {
            if(!ModelState.IsValid)
            {
                return View("Edit",category);
            }        

            category.ImageName = await Helper.UploadImage(Files, "Categories");

            clsCategories.Save(category);
            return RedirectToAction("List");
        }

        public IActionResult Delete(int categoryId)
        {
            clsCategories.Delete(categoryId);

            return RedirectToAction("List");
        }
    }
}
