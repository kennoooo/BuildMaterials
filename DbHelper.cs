using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace BuildMaterials
{
    internal static class DbHelper
    {
        public static void DiscardChanges()
        {
            foreach (DbEntityEntry entry in Core.DB.ChangeTracker.Entries().ToList())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.State = EntityState.Detached;
                }
                else if (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    entry.Reload();
                }
            }
        }

        public static int NextProductId()
        {
            return Core.DB.Products.Any() ? Core.DB.Products.Max(p => p.ProductId) + 1 : 1;
        }

        public static int NextOrderId()
        {
            return Core.DB.Orders.Any() ? Core.DB.Orders.Max(o => o.OrderId) + 1 : 1;
        }

        public static int NextReceiveCode()
        {
            return Core.DB.Orders.Any() ? Core.DB.Orders.Max(o => o.ReceiveCode) + 1 : 901;
        }

        public static void DeletePhotoIfUnused(string photoPath, int productId)
        {
            if (string.IsNullOrWhiteSpace(photoPath))
            {
                return;
            }

            bool usedByOther = Core.DB.Products.Any(p => p.Photo == photoPath && p.ProductId != productId);
            if (!usedByOther)
            {
                ImageHelper.DeleteFile(photoPath);
            }
        }
    }
}
