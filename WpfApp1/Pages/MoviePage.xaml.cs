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
    /// Логика взаимодействия для MoviePage.xaml
    /// </summary>
    public partial class MoviePage : Page
    {
        private pr14SattarovaEntities1 db;
        private Movies movie;
        public MoviePage(Movies movie)
        {
            InitializeComponent();
            db = new pr14SattarovaEntities1();
            this.movie = movie;
            LoadMovie();
            LoadSessions();
        }
        private void LoadMovie()
        {
            TitleText.Text = movie.Title;
            RatingText.Text = $"⭐ {movie.Rating:F1}";
            DateText.Text = $"📅 С: {movie.StartDate:dd.MM.yyyy}";
            GenresText.Text = $"🎭 {movie.Genres}";
            DescText.Text = $"📖 {movie.Description}";
            AgeText.Text = movie.AgeRating == 0 ? "0+" : $"{movie.AgeRating}+";
        }

        private void LoadSessions()
        {
            var sessions = db.Sessions.Where(s => s.MovieId == movie.MovieId && s.SessionDate >= DateTime.Today)
                                      .OrderBy(s => s.SessionDate)
                                      .ThenBy(s => s.SessionTime)
                                      .ToList();

            foreach (var session in sessions)
            {
                session.Halls = db.Halls.FirstOrDefault(h => h.HallId == session.HallId);
            }

            SessionsList.ItemsSource = sessions;
        }

        private void Session_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Для бронирования нужно войти в аккаунт!",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                MainWindow.Instance.NavigateTo(new LoginPage());
                return;
            }

            var border = sender as Border;
            var session = border?.DataContext as Sessions;
            if (session != null)
            {
                MainWindow.Instance.NavigateTo(new SessionPage(session));
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new MainPage());
        }
    }
}