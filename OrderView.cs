using System.Linq;

namespace BuildMaterials
{
    /// <summary>Заказ в виде, удобном для вывода в списке.</summary>
    internal class OrderView
    {
        public OrderView(Orders order)
        {
            Order = order;
        }

        public Orders Order { get; private set; }

        /// <summary>Артикул заказа: «артикул, количество, артикул, количество...».</summary>
        public string Article
        {
            get { return OrderComposition.ToText(Order); }
        }

        public string Status
        {
            get { return Order.OrderStatuses.StatusName; }
        }

        public string Address
        {
            get { return Order.PickupPoints.Address; }
        }

        public string OrderDateText
        {
            get { return Order.OrderDate.ToString("dd.MM.yyyy"); }
        }

        public string DeliveryDateText
        {
            get { return Order.DeliveryDate.ToString("dd.MM.yyyy"); }
        }
    }

    /// <summary>Преобразование состава заказа в строку и обратно.</summary>
    internal static class OrderComposition
    {
        public static string ToText(Orders order)
        {
            return string.Join(", ", order.OrderItems
                .OrderBy(item => item.ProductId)
                .Select(item => item.Products.Article + ", " + item.Quantity));
        }
    }
}
