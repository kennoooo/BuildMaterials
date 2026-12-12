using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BuildMaterials
{
    public partial class ProductsWindow : Window
    {
        private const string AdminRole = "Администратор";
        private const string ManagerRole = "Менеджер";

        private List<ProductView> allProducts = new List<ProductView>();
        private bool isReady;
        private bool isAdmin;
        private bool canSearch;

        public ProductsWindow()
        {
            InitializeComponent();
            ApplyRole();
            FillFilterList();
            LoadProducts();
            isReady = true;
            UpdateList();
        }

        /// <summary>Настраивает интерфейс под роль: гость и клиент только смотрят, менеджер ищет и фильтрует, администратор ещё и редактирует.</summary>
        private void ApplyRole()
        {
            string roleName = "Гость";
            string fullName = "Гость";
            if (Core.CurrentUser != null)
            {
                roleName = Core.CurrentUser.Roles.RoleName;
                fullName = Core.CurrentUser.FullName;
            }

            UserNameTextBlock.Text = fullName;
            RoleTextBlock.Text = roleName;
            isAdmin = roleName == AdminRole;
            canSearch = isAdmin || roleName == ManagerRole;

            ToolPanel.Visibility = canSearch ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = canSearch ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            HintTextBlock.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            CountTextBlock.Visibility = canSearch ? Visibility.Visible : Visibility.Collapsed;
        }

        private void FillFilterList()
        {
            List<string> items = new List<string>();
            items.Add("Все производители");
            try
            {
                items.AddRange(Core.DB.Manufacturers.OrderBy(x => x.ManufacturerName).Select(x => x.ManufacturerName).ToList());
            }
            catch (Exception)
            {
                // ошибка подключения будет показана при загрузке товаров
            }
            FilterComboBox.ItemsSource = items;
            FilterComboBox.SelectedIndex = 0;
        }

        /// <summary>Загружает товары из базы данных вместе со связанными справочниками.</summary>
        private void LoadProducts()
        {
            try
            {
                List<Products> products = Core.DB.Products
                    .Include("Categories")
                    .Include("Manufacturers")
                    .Include("Suppliers")
                    .Include("Units")
                    .OrderBy(p => p.ProductId)
                    .ToList();
                allProducts = products.Select(p => new ProductView(p)).ToList();
            }
            catch (Exception ex)
            {
                allProducts = new List<ProductView>();
                UserMessages.Error("Не удалось загрузить товары из базы данных.\n\n" + ex.Message, "Ошибка загрузки");
            }
        }

        /// <summary>Применяет поиск, фильтр и сортировку одновременно (все условия читаются из элементов управления).</summary>
        private void UpdateList()
        {
            if (!isReady)
            {
                return;
            }

            IEnumerable<ProductView> result = allProducts;

            if (canSearch)
            {
                string query = SearchTextBox.Text.Trim().ToLower();
                if (query != string.Empty)
                {
                    // каждое слово запроса должно встретиться хотя бы в одном текстовом поле товара
                    string[] words = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    result = result.Where(p => words.All(word => p.SearchText.Contains(word)));
                }

                string selectedFilter = FilterComboBox.SelectedItem as string;
                if (FilterComboBox.SelectedIndex > 0 && selectedFilter != null)
                {
                    result = result.Where(p => p.Manufacturer == selectedFilter);
                }


                switch (SortComboBox.SelectedIndex)
                {
                    case 1: result = result.OrderBy(p => p.Quantity); break;
                    case 2: result = result.OrderByDescending(p => p.Quantity); break;
                    case 3: result = result.OrderBy(p => p.Price); break;
                    case 4: result = result.OrderByDescending(p => p.Price); break;
                    case 5: result = result.OrderBy(p => p.Discount); break;
                    case 6: result = result.OrderByDescending(p => p.Discount); break;
                }
            }

            List<ProductView> shown = result.ToList();
            ProductsListBox.ItemsSource = shown;
            EmptyTextBlock.Visibility = shown.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            CountTextBlock.Text = "Показано товаров: " + shown.Count + " из " + allProducts.Count;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateList();
        }

        private void Filters_Changed(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            LoginWindow window = new LoginWindow();
            window.Show();
            Close();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow window = new OrdersWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        /// <summary>Двойной щелчок по товару открывает форму редактирования (только для администратора).</summary>
        private void ProductItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ListBoxItem item = sender as ListBoxItem;
            ProductView selected = item == null ? null : item.DataContext as ProductView;
            if (isAdmin && selected != null)
            {
                OpenEditor(selected.Product);
            }
        }

        /// <summary>Открывает форму добавления (product == null) или редактирования; одновременно может быть открыта только одна форма.</summary>
        private void OpenEditor(Products product)
        {
            if (ProductEditWindow.IsOpened)
            {
                UserMessages.Warning("Окно редактирования товара уже открыто.\nЗакройте его, прежде чем открыть другое.",
                    "Окно уже открыто");
                return;
            }

            ProductEditWindow window = new ProductEditWindow(product);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadProducts();
                UpdateList();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            ProductView selected = ProductsListBox.SelectedItem as ProductView;
            if (selected == null)
            {
                UserMessages.Info("Выберите в списке товар, который нужно удалить.", "Товар не выбран");
                return;
            }

            Products product = selected.Product;
            try
            {
                if (Core.DB.OrderItems.Any(item => item.ProductId == product.ProductId))
                {
                    UserMessages.Warning("Товар «" + product.ProductName + "» нельзя удалить, потому что он присутствует в заказах.\n" +
                        "Сначала удалите заказы с этим товаром или измените их состав.", "Удаление невозможно");
                    return;
                }

                if (!UserMessages.Confirm("Удалить товар «" + product.ProductName + "»?\nЭто действие необратимо.",
                    "Подтверждение удаления"))
                {
                    return;
                }

                string photo = product.Photo;
                int productId = product.ProductId;
                Core.DB.Products.Remove(product);
                Core.DB.SaveChanges();
                DbHelper.DeletePhotoIfUnused(photo, productId);
                LoadProducts();
                UpdateList();
                UserMessages.Info("Товар удалён.", "Удаление выполнено");
            }
            catch (Exception ex)
            {
                DbHelper.DiscardChanges();
                UserMessages.Error("Не удалось удалить товар.\n\n" + ex.Message, "Ошибка удаления");
            }
        }
    }
}
