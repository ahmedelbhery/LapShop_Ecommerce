using LapShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LapShop.BL
{
    public interface IOs
    {
        public List<TbO> GetAll();
        public TbO GetById(int id);
        public bool Save(TbO os);
        public bool Delete(int id);
    }

    public class ClsOs : IOs
    {
        LapShopContext ctx;
        public ClsOs(LapShopContext context)
        {
            ctx = context;
        }
        public List<TbO> GetAll()
        {
            try
            {
                var lstOs = ctx.TbOs.Where(a => a.CurrentState == 1).ToList();
                return lstOs;
            }
            catch (Exception ex)
            {
                return new List<TbO>();
            }
        }
        public TbO GetById(int id)
        {
            try
            {
                var os = ctx.TbOs.FirstOrDefault(a => a.OsId == id && a.CurrentState == 1);
                return os;
            }
            catch (Exception ex)
            {
                return new TbO();
            }
        }
        public bool Save(TbO os)
        {
            try
            {
                os.CreatedBy = "1";
                os.CreatedDate = DateTime.Now;
                if (os.OsId == 0)
                {
                    ctx.TbOs.Add(os);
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
