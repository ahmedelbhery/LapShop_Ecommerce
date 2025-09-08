using LapShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LapShop.BL
{
    public interface ISliders
    {
        public List<TbSlider> GetAll();
        public TbSlider GetById(int id);
        public bool Save(TbSlider os);
        public bool Delete(int id);
    }

    public class ClsSliders : ISliders
    {
        LapShopContext ctx;
        public ClsSliders(LapShopContext context)
        {
            ctx = context;
        }
        public List<TbSlider> GetAll()
        {
            try
            {
                var lstOs = ctx.TbSliders.Where(a => a.CurrentState == 1).ToList();
                return lstOs;
            }
            catch (Exception ex)
            {
                return new List<TbSlider>();
            }
        }
        public TbSlider GetById(int id)
        {
            try
            {
                var os = ctx.TbSliders.FirstOrDefault(a => a.SliderId == id && a.CurrentState == 1);
                return os;
            }
            catch (Exception ex)
            {
                return new TbSlider();
            }
        }
        public bool Save(TbSlider os)
        {
            try
            {
                os.CreatedBy = "1";
                os.CreatedDate = DateTime.Now;
                if (os.SliderId == 0)
                {
                    ctx.TbSliders.Add(os);
                }
                else
                {
                    ctx.Entry(os).State = EntityState.Modified;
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
                var os = GetById(id);
                os.CurrentState = 0;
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
