using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BuildMaterials
{
    public partial class OrdersWindow : Window
    {
        private bool isAdmin;

        public OrdersWindow()
        {
            InitializeComponent();
            UserNameTextBlock.Text = Core.CurrentUser.FullName;
            RoleTextBlock.Text = Core.CurrentUser.Roles.RoleName;
            // просматривать заказы может менеджер и администратор, менять — только администратор
            isAdmin = Core.CurrentUser.Roles.RoleName == "Администратор";
            AddButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            HintTextBlock.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                List<Orders> orders = Core.DB.Orders
                    .Include("OrderStatuses")
                    .Include("PickupPoints")
                    .Include("OrderItems.Products")
                    .OrderBy(o => o.OrderId)
                    .ToList();
                List<OrderView> views = orders.Select(o => new OrderView(o)).ToList();
                OrdersListBox.ItemsSource = views;
                EmptyTextBlock.Visibility = views.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                UserMessages.Error("Не удалось загрузить заказы из базы данных.\n\n" + ex.Message, "Ошибка загрузки");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        /// <summary>Двойной щелчок по заказу открывает форму редактирования (только для администратора).</summary>
        private void OrderItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ListBoxItem item = sender as ListBoxItem;
            OrderView selected = item == null ? null : item.DataContext as OrderView;
            if (isAdmin && selected != null)
            {
                OpenEditor(selected.Order);
            }
        }

        private void OpenEditor(Orders order)
        {
            OrderEditWindow window = new OrderEditWindow(order);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            OrderView selected = OrdersListBox.SelectedItem as OrderView;
            if (selected == null)
            {
                UserMessages.Info("Выберите в списке заказ, который нужно удалить.", "Заказ не выбран");
                return;
            }

            if (!UserMessages.Confirm("Удалить заказ «" + selected.Article + "» от " + selected.OrderDateText +
                "?\nЭто действие необратимо.", "Подтверждение удаления"))
            {
                return;
            }

            try
            {
                Orders order = selected.Order;
                // сначала удаляется состав заказа, затем сам заказ
                Core.DB.OrderItems.RemoveRange(order.OrderItems.ToList());
                Core.DB.Orders.Remove(order);
                Core.DB.SaveChanges();
                LoadOrders();
                UserMessages.Info("Заказ удалён.", "Удаление выполнено");
            }
            catch (Exception ex)
            {
                DbHelper.DiscardChanges();
                UserMessages.Error("Не удалось удалить заказ.\n\n" + ex.Message, "Ошибка удаления");
            }
        }
    }
}
