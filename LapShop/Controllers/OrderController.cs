using BL;
using LapShop.BL;
using LapShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace LapShop.Controllers
{
    public class OrderController : Controller
    {
        IItems iItemServces;
        UserManager<ApplicationUser> _userManager;
        ISalesInvoice salesInvoiceService;
        public OrderController(IItems itemServce,UserManager<ApplicationUser> userManager , ISalesInvoice SalesInvoiceService)
        {
            iItemServces = itemServce;
            _userManager = userManager;
            salesInvoiceService = SalesInvoiceService;
        }
        public IActionResult Cart()
        {
            string sessionCart  = string.Empty;
            if (HttpContext.Request.Cookies["Cart"] != null)
            {
                 sessionCart = HttpContext.Request.Cookies["Cart"];
            }
            var cart = JsonConvert.DeserializeObject<ShoppingCart>(sessionCart);
            return View(cart);
        }
        public IActionResult AddToCart(int itemId)
        {
            ShoppingCart cart;
            if (HttpContext.Request.Cookies["Cart"] != null)
            {
                cart = JsonConvert.DeserializeObject<ShoppingCart>(HttpContext.Request.Cookies["Cart"]);
            }
            else
            {
                cart = new ShoppingCart();
            }
            var item = iItemServces.GetById(itemId);

            var itemInList = cart.lstItems.Where(a => a.ItemId == itemId).FirstOrDefault();

            if (itemInList != null) {
                itemInList.Qty++;
                itemInList.Total = itemInList.Qty * itemInList.Price;
            }
            else
            {
                cart.lstItems.Add(new ShoppingCartItem
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    ImageName = item.ImageName,
                    Price = item.SalesPrice,
                    Qty = 1,
                    Total = item.SalesPrice
                });
            }
            cart.Total = cart.lstItems.Sum(a => a.Total);

            HttpContext.Response.Cookies.Append("Cart",JsonConvert.SerializeObject(cart));

            return RedirectToAction("Cart");
        }

        public IActionResult MyOrders()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> OrderSuccess()
        {
            string sessionCart = string.Empty;
            if (HttpContext.Request.Cookies["Cart"] != null)
            {
                sessionCart = HttpContext.Request.Cookies["Cart"];
            }
            var cart = JsonConvert.DeserializeObject<ShoppingCart>(sessionCart);
            await SaveOrder(cart);
            return View();
        }

        async Task SaveOrder(ShoppingCart oShopingCart)
        {
            try
            {
                List<TbSalesInvoiceItem> lstInvoiceItems = new List<TbSalesInvoiceItem>();
                foreach (var item in oShopingCart.lstItems)
                {
                    lstInvoiceItems.Add(new TbSalesInvoiceItem()
                    {
                        ItemId = item.ItemId,
                        Qty = item.Qty,
                        InvoicePrice = item.Price
                    });
                }

                var user = await _userManager.GetUserAsync(User);

                TbSalesInvoice oSalesInvoice = new TbSalesInvoice()
                {
                    InvoiceDate = DateTime.Now,
                    CustomerId = Guid.Parse(user.Id),
                    DelivryDate = DateTime.Now.AddDays(5),
                    CreatedBy = user.Id,
                    CreatedDate = DateTime.Now
                };

                salesInvoiceService.Save(oSalesInvoice, lstInvoiceItems, true);
            }
            catch (Exception ex)
            {

            }
        }
    }
}
