using LapShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LapShop.BL
{
    public interface IItems
    {
        public List<TbItem> GetAll();
        public List<VwItem> GetAllItemsData(int? categoryId);
        public List<VwItem> GetRecommendedItems(int itemId);
        public TbItem GetById(int id);
        public VwItem GetItemId(int id);
        public bool Save(TbItem item);
        public bool Delete(int id);
    }

    public class ClsItems : IItems
    {
        LapShopContext ctx;
        public ClsItems(LapShopContext context)
        {
            ctx = context;
        }
        public List<TbItem> GetAll()
        {
            try
            {               
                var lstItems = ctx.TbItems.Where(a => a.CurrentState == 1).ToList();
                return lstItems;
            }
            catch (Exception ex)
            {
                return new List<TbItem>();
            }
        }
        public List<VwItem> GetAllItemsData(int? categoryId)
        {
            try
            {
                var lstItems = ctx.VwItems.Where(a => (a.CategoryId==categoryId || categoryId==0 || categoryId == null)
                                                       && a.CurrentState== 1 && !string.IsNullOrEmpty(a.ItemName))
                                           .OrderByDescending(a => a.CreatedDate).ToList();
                return lstItems;
            }
            catch (Exception ex)
            {
                return new List<VwItem>();
            }
        }
        public List<VwItem> GetRecommendedItems(int itemId)
        {
            try
            {
                var item = GetById(itemId);
                var lstItems = ctx.VwItems.Where(a => (a.SalesPrice>item.SalesPrice-50 
                                                       && a.SalesPrice<item.SalesPrice+50)
                                                       && a.CurrentState == 1 )
                                           .OrderByDescending(a => a.CreatedDate).ToList();
                return lstItems;
            }
            catch (Exception ex)
            {
                return new List<VwItem>();
            }
        }
        public TbItem GetById(int id)
        {
            try
            {
                var item = ctx.TbItems.FirstOrDefault(a => (a.ItemId == id) && a.CurrentState == 1);
                return item;
            }
            catch (Exception ex)
            {
                return new TbItem();
            }
        }
        public VwItem GetItemId(int id)
        {
            try
            {
                var item = ctx.VwItems.FirstOrDefault(a => (a.ItemId == id) && a.CurrentState == 1);
                return item;
            }
            catch (Exception ex)
            {
                return new VwItem();
            }
        }
        public bool Save(TbItem item)
        {
            try
            {
                item.CreatedBy = "1";
                item.CreatedDate = DateTime.Now;
                if (item.ItemId == 0)
                {
                    item.CurrentState = 1;
                    ctx.TbItems.Add(item);
                }
                else
                {
                    ctx.Entry(item).State = EntityState.Modified;
                }
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool Delete(int id)
        {
            try
            {
                var item = GetById(id);
                item.CurrentState = 0;
                ctx.Entry(item).State = EntityState.Modified;
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
