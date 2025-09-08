using LapShop.Models;

namespace LapShop.BL
{
    public interface IItemImages
    {
        public List<TbItemImage> GetByItemId(int id);
    }

    public class ClsItemImages : IItemImages
    {
        LapShopContext ctx;
        public ClsItemImages(LapShopContext context)
        {
            ctx = context;
        }

        public List<TbItemImage> GetByItemId(int id)
        {
            try
            {
                var item = ctx.TbItemImages.Where(a => a.ItemId == id).ToList();
                return item;
            }
            catch
            {
                return new List<TbItemImage>();
            }
        }
    }
}
