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
    /// Логика взаимодействия для SessionPage.xaml
    /// </summary>
    public partial class SessionPage : Page
    {
        private pr14SattarovaEntities1 db;
        private Sessions session;
        private Halls hall;
        private Seats selectedSeat;
        public SessionPage()
        {
            InitializeComponent();
            db = new pr14SattarovaEntities1();
            this.session = session;
            this.session.Movies = db.Movies.FirstOrDefault(m => m.MovieId == session.MovieId);
            this.hall = db.Halls.FirstOrDefault(h => h.HallId == session.HallId);

            LoadInfo();
            LoadSeats();
        }

        private void LoadInfo()
        {
            MovieTitle.Text = session.Movies.Title;
            SessionInfo.Text = $" {session.SessionDate:dd.MM.yyyy} |  {session.SessionTime}";
            HallInfo.Text = $"{hall.HallName} | Рейтинг зала: {new string( hall.HallRating)}";
        }

        private void LoadSeats()
        {
            var bookedSeats = db.Tickets.Where(t => t.SessionId == session.SessionId)
                                        .Select(t => t.SeatId)
                                        .ToList();

            var allSeats = db.Seats.Where(s => s.HallId == hall.HallId)
                                   .OrderBy(s => s.RowNum)
                                   .ThenBy(s => s.SeatNum)
                                   .ToList();

            foreach (var seat in allSeats)
            {
                Button seatBtn = new Button
                {
                    Content = $"{seat.RowNum}-{seat.SeatNum}",
                    Width = 50,
                    Height = 40,
                    Margin = new Thickness(3),
                    Tag = seat,
                    Background = Brushes.LightGray
                };

                if (bookedSeats.Contains(seat.SeatId))
                {
                    seatBtn.Background = Brushes.Red;
                    seatBtn.IsEnabled = false;
                    seatBtn.Content += " 🚫";
                }

                seatBtn.Click += Seat_Click;
                SeatsPanel.Children.Add(seatBtn);
            }
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var seat = btn.Tag as Seats;

            if (selectedSeat != null)
            {
                var oldBtn = FindButtonBySeat(selectedSeat);
                if (oldBtn != null)
                    oldBtn.Background = Brushes.LightGray;
            }

            if (selectedSeat == seat)
            {
                selectedSeat = null;
                SelectedSeatText.Text = "Выбрано: нет";
                btn.Background = Brushes.LightGray;
            }
            else
            {
                selectedSeat = seat;
                SelectedSeatText.Text = $"Выбрано: {seat.RowNum} ряд, {seat.SeatNum} место";
                btn.Background = Brushes.Green;
            }
        }

        private Button FindButtonBySeat(Seats seat)
        {
            foreach (Button btn in SeatsPanel.Children)
            {
                if (btn.Tag == seat)
                    return btn;
            }
            return null;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSeat != null)
            {
                var btn = FindButtonBySeat(selectedSeat);
                if (btn != null)
                    btn.Background = Brushes.LightGray;
                selectedSeat = null;
                SelectedSeatText.Text = "Выбрано: нет";
            }
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSeat == null)
            {
                MessageBox.Show("Выберите место!", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MainWindow.Instance.NavigateTo(new BookingPage(session, selectedSeat, session.TicketPrice));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new MoviePage(session.Movies));
        }
    }
}
        
