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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private pr14SattarovaEntities1 db;
        public RegisterPage()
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

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameBox.Text.Trim();
            string login = LoginBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirm = ConfirmBox.Password;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(login) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Заполните все поля!";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            if (password != confirm)
            {
                ErrorText.Text = "Пароли не совпадают!";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            if (db.Users.Any(u => u.Login == login))
            {
                ErrorText.Text = "Логин уже существует!";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            Users newUser = new Users
            {
                Login = login,
                PasswordHash = HashPassword(password),
                Email = email,
                FullName = fullName,
                RegisteredDate = DateTime.Now,
                UserRole = "User"
            };

            db.Users.Add(newUser);
            db.SaveChanges();

            MessageBox.Show("Регистрация успешна! Теперь вы можете войти.",
                           "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            MainWindow.Instance.NavigateTo(new LoginPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new LoginPage());
        }
    }
}
    