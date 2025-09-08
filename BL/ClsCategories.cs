using LapShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LapShop.BL
{
    public interface ICategories
    {
        public List<TbCategory> GetAll();
        public TbCategory GetById(int id);
        public bool Save(TbCategory category);
        public bool Delete(int id);
    }
    public class ClsCategories : ICategories
    {
        LapShopContext ctx;
        public ClsCategories(LapShopContext context)
        {
            ctx = context;
        }
        public List<TbCategory> GetAll()
        {
            try
            {
                var lstCategories = ctx.TbCategories.Where(a => a.CurrentState == 1).ToList();
                return lstCategories;
            }
            catch (Exception ex)
            {
                return new List<TbCategory>();
            }
        }
        public TbCategory GetById(int id)
        {
            try
            {
                var category = ctx.TbCategories.FirstOrDefault(a => a.CategoryId == id && a.CurrentState == 1);
                return category;
            }
            catch (Exception ex)
            {
                return new TbCategory();
            }
        }
        public bool Save(TbCategory category)
        {
            try
            {
                category.CreatedBy = "1";
                category.CreatedDate = DateTime.Now;
                if (category.CategoryId == 0)
                {
                    ctx.TbCategories.Add(category);
                }
                else
                {
                    ctx.Entry(category).State = EntityState.Modified;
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
                var category = GetById(id);
                category.CurrentState = 0;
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
