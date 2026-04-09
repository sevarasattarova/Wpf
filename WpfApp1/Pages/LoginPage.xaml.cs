using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private pr14SattarovaEntities1 db;
        public LoginPage()
        {
            InitializeComponent();
            db = new pr14SattarovaEntities1();
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Заполните все поля!";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            string hash = HashPassword(password);
            var user = db.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == hash);

            if (user != null)
            {
                App.CurrentUser = user;
                MessageBox.Show($"Добро пожаловать, {user.FullName ?? user.Login}!",
                               "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                MainWindow.Instance.NavigateTo(new MainPage());
            }
            else
            {
                ErrorText.Text = "Неверный логин или пароль!";
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new RegisterPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new MainPage());
        }
    }
}