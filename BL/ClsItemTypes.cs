using LapShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LapShop.BL
{
    public interface IItemTypes
    {
        public List<TbItemType> GetAll();
        public TbItemType GetById(int id);
        public bool Save(TbItemType itemType);
        public bool Delete(int id);
    }

    public class ClsItemTypes : IItemTypes
    {
        LapShopContext ctx;
        public ClsItemTypes(LapShopContext context)
        {
            ctx = context;
        }
        public List<TbItemType> GetAll()
        {
            try
            {
                var lstItemTypes = ctx.TbItemTypes.Where(a => a.CurrentState == 1).ToList();
                return lstItemTypes;
            }
            catch (Exception ex)
            {
                return new List<TbItemType>();
            }
        }
        public TbItemType GetById(int id)
        {
            try
            {
                var itemType = ctx.TbItemTypes.FirstOrDefault(a => a.ItemTypeId == id && a.CurrentState == 1);
                return itemType;
            }
            catch (Exception ex)
            {
                return new TbItemType();
            }
        }
        public bool Save(TbItemType itemType)
        {
            try
            {
                itemType.CreatedBy = "1";
                itemType.CreatedDate = DateTime.Now;
                if (itemType.ItemTypeId == 0)
                {
                    ctx.TbItemTypes.Add(itemType);
                }
                else
                {
                    ctx.Entry(itemType).State = EntityState.Modified;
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
                var itemType = GetById(id);
                itemType.CurrentState = 0;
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
