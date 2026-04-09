using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private pr14SattarovaEntities1 db;
        private List<Movies> allMovies;
        public MainPage()
        {
            InitializeComponent();
            db = new pr14SattarovaEntities1();
            LoadMovies();
            UpdateUI();
        }
        private void LoadMovies()
        {
            allMovies = db.Movies.OrderByDescending(m => m.StartDate).ToList();
            MoviesList.ItemsSource = allMovies;
        }

        private void UpdateUI()
        {
            if (App.CurrentUser != null)
            {
                LoginBtn.Visibility = Visibility.Collapsed;
                LogoutBtn.Visibility = Visibility.Visible;
                ProfileBtn.Visibility = Visibility.Visible;
            }
            else
            {
                LoginBtn.Visibility = Visibility.Visible;
                LogoutBtn.Visibility = Visibility.Collapsed;
                ProfileBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void FilterMovies()
        {
            string search = SearchBox.Text.ToLower();
            var filtered = allMovies.Where(m =>
                string.IsNullOrEmpty(search) || m.Title.ToLower().Contains(search));

            if (SortCombo.SelectedIndex == 0)
                filtered = filtered.OrderBy(m => m.Title);
            else
                filtered = filtered.OrderByDescending(m => m.Rating);

            MoviesList.ItemsSource = filtered.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterMovies();
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterMovies();
        }

        private void Movie_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var movie = border?.DataContext as Movies;
            if (movie != null)
            {
                MainWindow.Instance.NavigateTo(new MoviePage(movie));
            }
        }

        private void ProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new ProfilePage());
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.NavigateTo(new LoginPage());
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            UpdateUI();
            MainWindow.Instance.NavigateTo(new MainPage());
        }
    }
}