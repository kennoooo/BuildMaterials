using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace BuildMaterials
{
    /// <summary>Вспомогательные операции с базой данных.</summary>
    internal static class DbHelper
    {
        /// <summary>Откат несохранённых изменений контекста после ошибки сохранения.</summary>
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

        /// <summary>ID нового товара: на единицу больше максимального в БД.</summary>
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

        /// <summary>Удаляет файл фото, если им не пользуется другой товар.</summary>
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
