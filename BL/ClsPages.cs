using Domains;
using LapShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LapShop.BL
{
    public interface IPages
    {
        public List<TbPages> GetAll();
        public TbPages GetById(int id);
        public bool Save(TbPages page);
        public bool Delete(int id);
    }

    public class ClsPages : IPages
    {
        LapShopContext ctx;
        public ClsPages(LapShopContext context)
        {
            ctx = context;
        }
        public List<TbPages> GetAll()
        {
            try
            {
                var lstpages = ctx.TbPages.Where(a => a.CurrentState == 1).ToList();
                return lstpages;
            }
            catch (Exception ex)
            {
                return new List<TbPages>();
            }
        }
        public TbPages GetById(int id)
        {
            try
            {
                var page = ctx.TbPages.FirstOrDefault(a => a.PageId == id && a.CurrentState == 1);
                return page;
            }
            catch (Exception ex)
            {
                return new TbPages();
            }
        }
        public bool Save(TbPages page)
        {
            try
            {
                page.CreatedBy = "1";
                page.CreatedDate = DateTime.Now;
                if (page.PageId == 0)
                {
                    ctx.TbPages.Add(page);
                }
                else
                {
                    ctx.Entry(page).State = EntityState.Modified;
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
                var page = GetById(id);
                page.CurrentState = 0;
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
