using System.Windows;

namespace BuildMaterials
{
    /// <summary>Окна сообщений с понятным заголовком и пиктограммой нужного типа.</summary>
    internal static class UserMessages
    {
        public static void Error(string text, string title = "Ошибка")
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void Warning(string text, string title = "Предупреждение")
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void Info(string text, string title = "Информация")
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>Предупреждение о необратимой операции с выбором «Да/Нет».</summary>
        public static bool Confirm(string text, string title = "Подтверждение")
        {
            return MessageBox.Show(text, title, MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) == MessageBoxResult.Yes;
        }
    }
}
