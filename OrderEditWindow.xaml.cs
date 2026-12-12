using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BuildMaterials
{
    public partial class OrderEditWindow : Window
    {
        private readonly Orders editedOrder;
        private readonly bool isNew;

        public OrderEditWindow(Orders order)
        {
            InitializeComponent();
            editedOrder = order;
            isNew = order == null;

            StatusComboBox.ItemsSource = Core.DB.OrderStatuses.OrderBy(s => s.OrderStatusId).ToList();
            PointComboBox.ItemsSource = Core.DB.PickupPoints.OrderBy(p => p.PickupPointId).ToList();

            if (isNew)
            {
                Title = "Добавление заказа — ООО «СтройМатериалы»";
                HeaderTextBlock.Text = "Добавление нового заказа";
                OrderDatePicker.SelectedDate = DateTime.Today;
            }
            else
            {
                Title = "Редактирование заказа — ООО «СтройМатериалы»";
                HeaderTextBlock.Text = "Редактирование заказа";
                FillFields();
            }
        }

        /// <summary>Подгружает в поля формы данные выбранного заказа из БД.</summary>
        private void FillFields()
        {
            ArticleTextBox.Text = OrderComposition.ToText(editedOrder);
            StatusComboBox.SelectedItem = editedOrder.OrderStatuses;
            PointComboBox.SelectedItem = editedOrder.PickupPoints;
            OrderDatePicker.SelectedDate = editedOrder.OrderDate;
            DeliveryDatePicker.SelectedDate = editedOrder.DeliveryDate;
        }

        /// <summary>
        /// Разбирает строку «артикул, количество, артикул, количество» в словарь «ID товара → количество».
        /// Ошибки добавляются в список errors.
        /// </summary>
        private static Dictionary<int, int> ParseComposition(string text, List<string> errors)
        {
            Dictionary<int, int> result = new Dictionary<int, int>();
            string[] parts = text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Trim()).ToArray();

            if (parts.Length == 0)
            {
                errors.Add("• Введите артикул заказа: артикул товара и количество через запятую, например G843H5, 2.");
                return result;
            }

            if (parts.Length % 2 != 0)
            {
                errors.Add("• Артикул заказа должен состоять из пар «артикул, количество». Сейчас одно значение лишнее или пропущено.");
                return result;
            }

            // сравнение артикулов без учёта регистра
            Dictionary<string, Products> products = Core.DB.Products.ToList()
                .ToDictionary(p => p.Article.ToUpperInvariant(), p => p);

            for (int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i];
                int quantity;
                Products product;

                if (!products.TryGetValue(article.ToUpperInvariant(), out product))
                {
                    errors.Add("• Товар с артикулом «" + article + "» не найден. Проверьте артикул и раскладку клавиатуры (латиница/кириллица).");
                    continue;
                }

                if (!int.TryParse(parts[i + 1], out quantity) || quantity <= 0)
                {
                    errors.Add("• Для артикула «" + article + "» количество должно быть целым числом больше 0.");
                    continue;
                }

                if (result.ContainsKey(product.ProductId))
                {
                    errors.Add("• Артикул «" + article + "» указан в заказе дважды. Объедините позиции в одну.");
                    continue;
                }

                result.Add(product.ProductId, quantity);
            }

            return result;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            List<string> errors = new List<string>();
            Dictionary<int, int> composition = ParseComposition(ArticleTextBox.Text, errors);

            if (StatusComboBox.SelectedItem == null)
            {
                errors.Add("• Выберите статус заказа из списка.");
            }

            if (PointComboBox.SelectedItem == null)
            {
                errors.Add("• Выберите адрес пункта выдачи из списка.");
            }

            DateTime? orderDate = OrderDatePicker.SelectedDate;
            DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;
            if (orderDate == null)
            {
                errors.Add("• Укажите дату заказа.");
            }

            if (deliveryDate == null)
            {
                errors.Add("• Укажите дату выдачи.");
            }

            if (orderDate != null && deliveryDate != null && deliveryDate < orderDate)
            {
                errors.Add("• Дата выдачи не может быть раньше даты заказа.");
            }

            if (errors.Count > 0)
            {
                UserMessages.Error("Заказ не сохранён. Исправьте ошибки:\n\n" + string.Join("\n", errors), "Ошибка ввода данных");
                return;
            }

            Orders order = isNew ? new Orders() : editedOrder;
            try
            {
                order.OrderStatuses = (OrderStatuses)StatusComboBox.SelectedItem;
                order.PickupPoints = (PickupPoints)PointComboBox.SelectedItem;
                order.OrderDate = orderDate.Value;
                order.DeliveryDate = deliveryDate.Value;

                if (isNew)
                {
                    order.OrderId = DbHelper.NextOrderId();
                    order.UserId = Core.CurrentUser.UserId;
                    order.ReceiveCode = DbHelper.NextReceiveCode();
                    Core.DB.Orders.Add(order);
                }

                ApplyComposition(order, composition);
                Core.DB.SaveChanges();

                UserMessages.Info(isNew ? "Заказ успешно добавлен." : "Изменения заказа сохранены.", "Сохранение выполнено");
                DialogResult = true;
            }
            catch (Exception ex)
            {
                DbHelper.DiscardChanges();
                UserMessages.Error("Не удалось сохранить заказ в базе данных.\n\n" + ex.Message, "Ошибка сохранения");
            }
        }

        /// <summary>Приводит состав заказа в БД к введённому: лишние позиции удаляются, новые добавляются, количество обновляется.</summary>
        private static void ApplyComposition(Orders order, Dictionary<int, int> composition)
        {
            List<OrderItems> existing = order.OrderItems.ToList();

            foreach (OrderItems item in existing)
            {
                if (!composition.ContainsKey(item.ProductId))
                {
                    Core.DB.OrderItems.Remove(item);
                }
            }

            foreach (KeyValuePair<int, int> pair in composition)
            {
                OrderItems item = existing.FirstOrDefault(i => i.ProductId == pair.Key);
                if (item == null)
                {
                    order.OrderItems.Add(new OrderItems { OrderId = order.OrderId, ProductId = pair.Key, Quantity = pair.Value });
                }
                else
                {
                    item.Quantity = pair.Value;
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
