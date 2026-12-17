using ChudoObuv.Models;
using System.Windows;

namespace ChudoObuv
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredLogin = LoginTextBox.Text.Trim();

            if (string.IsNullOrEmpty(enteredLogin))
            {
                MessageBox.Show(
                    "Поле логина не заполнено.\nПожалуйста, введите ваш логин из списка пользователей системы и повторите попытку.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                LoginTextBox.Focus();
                return;
            }

            User? foundUser = AppSession.TestUsers
                .FirstOrDefault(u => u.Login == enteredLogin);

            if (foundUser == null)
            {
                MessageBox.Show(
                    $"Пользователь с логином «{enteredLogin}» не найден в системе.\nПроверьте правильность раскладки клавиатуры и регистра символов или войдите как гость.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                LoginTextBox.SelectAll();
                LoginTextBox.Focus();
                return;
            }

            AppSession.CurrentUser = foundUser;
            OpenCatalogWindow();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            AppSession.CurrentUser = null;
            OpenCatalogWindow();
        }

        private void OpenCatalogWindow()
        {
            MainWindow catalogWindow = new MainWindow();
            catalogWindow.Show();
            Close();
        }
    }
}
