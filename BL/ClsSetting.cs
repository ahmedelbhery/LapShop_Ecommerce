using Domains;
using LapShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LapShop.BL
{
    public interface ISetting
    {
        public TbSettings GetAll();
        public bool Save(TbSettings setting);
    }

    public class ClsSetting : ISetting
    {
        LapShopContext ctx;
        public ClsSetting(LapShopContext context)
        {
            ctx = context;
        }
        public TbSettings GetAll()
        {
            try
            {
                var lstsettings = ctx.TbSettings.FirstOrDefault();
                return lstsettings;
            }
            catch (Exception ex)
            {
                return new TbSettings();
            }
        }
        public bool Save(TbSettings setting)
        {
            try
            {
                ctx.Entry(setting).State = EntityState.Modified;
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
