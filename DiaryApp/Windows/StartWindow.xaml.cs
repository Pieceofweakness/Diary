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
using System.Windows.Shapes;
using DiaryApp.Data;

namespace DiaryApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для StartWindow.xaml
    /// </summary>
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
        }

        private void booksBut_Click(object sender, RoutedEventArgs e)
        {

            BooksWindow booksWindow = new BooksWindow();
            this.Hide();
            booksWindow.ShowDialog();
            this.Show();
        }

        private void filmsBut_Click(object sender, RoutedEventArgs e)
        {
            FilmsWindow filmsWindow = new FilmsWindow();
            this.Hide();
            filmsWindow.ShowDialog();
            this.Show();
        }

        private void gamesBut_Click(object sender, RoutedEventArgs e)
        {
            GamesWindow gamesWindow = new GamesWindow();
            this.Hide();
            gamesWindow.ShowDialog();
            this.Show();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized) this.WindowState = WindowState.Normal;
            else this.WindowState = WindowState.Maximized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
