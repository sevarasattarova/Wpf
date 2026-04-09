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
    /// Логика взаимодействия для BookingPage.xaml
    /// </summary>
    public partial class BookingPage : Page
    {
        private pr14SattarovaEntities1 db;
        private Sessions session;
        private Seats seat;
        private decimal price;
        public BookingPage(Sessions session, Seats seat, decimal price)
        {
            InitializeComponent();
            db = new pr14SattarovaEntities1();
            this.session = session;
            this.seat = seat;
            this.price = price;

            LoadInfo();
        }

        private void LoadInfo()
        {
            var movie = db.Movies.FirstOrDefault(m => m.MovieId == session.MovieId);
            var hall = db.Halls.FirstOrDefault(h => h.HallId == session.HallId);

            MovieText.Text = $" {movie.Title}";
            HallText.Text = $" {hall.HallName}";
            DateTimeText.Text = $" {session.SessionDate:dd.MM.yyyy} |  {session.SessionTime}";
            SeatText.Text = $" {seat.RowNum} ряд, {seat.SeatNum} место";
            PriceText.Text = $"Сумма: {price} ₽";
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Tickets ticket = new Tickets
                {
                    UserId = App.CurrentUser.UserId,
                    SessionId = session.SessionId,
                    SeatId = seat.SeatId,
                    BookingDate = DateTime.Now,
                    IsPaid = true
                };

                db.Tickets.Add(ticket);
                db.SaveChanges();

                MessageBox.Show("Билет успешно приобретен!", "Успех",
                               MessageBoxButton.OK, MessageBoxImage.Information);

                MainWindow.Instance.NavigateTo(new MainPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new SessionPage(session));
        }
    }
}
        
