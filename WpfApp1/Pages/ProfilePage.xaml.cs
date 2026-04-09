using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        private pr14SattarovaEntities1 db;

        public ProfilePage()
        {
            InitializeComponent();
            db = new pr14SattarovaEntities1();
            LoadProfile();
            LoadTickets();
        }

        private void LoadProfile()
        {
            if (App.CurrentUser != null)
            {
                NameText.Text = string.IsNullOrEmpty(App.CurrentUser.FullName) ? "Не указано" : App.CurrentUser.FullName;
                LoginText.Text = App.CurrentUser.Login;
                EmailText.Text = string.IsNullOrEmpty(App.CurrentUser.Email) ? "Не указан" : App.CurrentUser.Email;
                RoleText.Text = App.CurrentUser.UserRole == "Admin" ? "Администратор" : "Пользователь";
                DateText.Text = App.CurrentUser.RegisteredDate.ToString("dd.MM.yyyy");
            }
        }

        private void LoadTickets()
        {
            var tickets = db.GetUserTickets(App.CurrentUser.UserId);

            if (tickets.Count == 0)
            {
                NoTicketsText.Visibility = Visibility.Visible;
                TicketsList.Visibility = Visibility.Collapsed;
            }
            else
            {
                NoTicketsText.Visibility = Visibility.Collapsed;
                TicketsList.Visibility = Visibility.Visible;
                TicketsList.ItemsSource = tickets;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new MainPage());
        }
    }

}