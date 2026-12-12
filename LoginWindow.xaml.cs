using System;
using System.Linq;
using System.Windows;

namespace BuildMaterials
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Core.CurrentUser = null;
            LoginTextBox.Focus();
        }

        /// <summary>Проверяет логин и пароль по таблице Users и открывает список товаров.</summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (login == string.Empty || password == string.Empty)
            {
                UserMessages.Warning("Введите логин и пароль, затем нажмите «Войти».\n" +
                    "Если учётной записи нет, нажмите «Войти как гость».", "Не заполнены поля");
                return;
            }

            try
            {
                Users user = Core.DB.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
                if (user == null)
                {
                    UserMessages.Error("Неверный логин или пароль.\nПроверьте раскладку клавиатуры и регистр букв и повторите ввод.",
                        "Ошибка авторизации");
                    PasswordBox.Clear();
                    PasswordBox.Focus();
                    return;
                }

                Core.CurrentUser = user;
                OpenProducts();
            }
            catch (Exception ex)
            {
                UserMessages.Error("Не удалось подключиться к базе данных.\n" +
                    "Проверьте, что SQL Server запущен, а строка подключения в App.config указана верно.\n\n" + ex.Message,
                    "Ошибка подключения");
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            OpenProducts();
        }

        private void OpenProducts()
        {
            ProductsWindow window = new ProductsWindow();
            window.Show();
            Close();
        }
    }
}
