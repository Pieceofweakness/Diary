using DiaryApp.Data.Books;
using DiaryApp.Data.Games;
using DiaryApp.Models;
using DiaryApp.Windows.Games;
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
using System.Windows.Shapes;
using static System.Reflection.Metadata.BlobBuilder;

namespace DiaryApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для GamesWindow.xaml
    /// </summary>
    public partial class GamesWindow : Window
    {
        private GamesRepository gamesRepository;
        private ObservableCollection<Game> games;

        public GamesWindow()
        {
            InitializeComponent();
            gamesRepository = new GamesRepository();
            games = new ObservableCollection<Game>(gamesRepository.GetAllGames());
            GamesGrid.ItemsSource = games;
            
        }


        private void butAddNewGame_Click(object sender, RoutedEventArgs e)
        {
            AddAndEditGameWindow addNewGame = new AddAndEditGameWindow(true);

            addNewGame.ShowDialog();
            if (addNewGame.ResultGame != null)
            {
                games.Add(addNewGame.ResultGame);
            }
        }

        private void GamesGrid_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.OriginalSource is DependencyObject depObj)
            {
                var row = FindParent<DataGridRow>(depObj);

                if (row != null && row.Item is Game selectedGame)
                {
                    AddAndEditGameWindow editGame = new AddAndEditGameWindow(false, selectedGame);
                    editGame.ShowDialog();

                    if (editGame.ResultGame != null)
                    {
                        GamesGrid.Items.Refresh();
                    }
                }
            }
        }

        private void butDeleteGame_Click(object sender, RoutedEventArgs e)
        {
            if (GamesGrid.SelectedItem is Game selectedGame)
            {
                var acceptWindow = MessageBox.Show($"Вы уверены в удалении игры {selectedGame.name_game}?", "Подтверждение: ", MessageBoxButton.YesNo);

                if (acceptWindow == MessageBoxResult.Yes)
                {
                    try
                    {
                        bool success = gamesRepository.DeleteGame(selectedGame);
                        if (success)
                        {
                            games.Remove(selectedGame);
                            MessageBox.Show($"Игра {selectedGame.name_game} успешно удалена");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось удалить игру, причина - {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите игру для удаления");
            }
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

        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);
            if (parentObject == null) return null;

            if (parentObject is T parent) return parent;
            return FindParent<T>(parentObject);
        }


    }

}
