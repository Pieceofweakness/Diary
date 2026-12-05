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
using DiaryApp.Models;
using DiaryApp.Data;
using DiaryApp.Data.Films;
using DiaryApp.Windows;
using System.Collections.ObjectModel;
using DiaryApp.Windows.Films;

namespace DiaryApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для FilmsWindow.xaml
    /// </summary>
    public partial class FilmsWindow : Window
    {
        private FilmsRepository filmsRepository;
        private ObservableCollection<Film> films;
        public FilmsWindow()
        {
            InitializeComponent();
            filmsRepository = new FilmsRepository();
            films = new ObservableCollection<Film>(filmsRepository.GetAllFilms());

            FilmsGrid.ItemsSource = films;

        }

        private void butAddNewFilm_Click(object sender, RoutedEventArgs e)
        {
            
            AddAndEditFilmWindow addNewFilm = new AddAndEditFilmWindow(true);
            addNewFilm.ShowDialog();

            if(addNewFilm.ResultFilm != null)
            {
                films.Add(addNewFilm.ResultFilm);
            }
        }

        private void butDeleteFilm_Click(object sender, RoutedEventArgs e)
        {
            if (FilmsGrid.SelectedItem is Film selectedFilm)
            {
                var acceptWindow = MessageBox.Show($"Вы уверены в удалении фильма {selectedFilm.name_film}?","Подтверждение: ", MessageBoxButton.YesNo);

                if (acceptWindow == MessageBoxResult.Yes)
                {
                    try
                    {
                        bool success = filmsRepository.DeleteFilm(selectedFilm);
                        if (success)
                        {
                            films.Remove(selectedFilm);
                            MessageBox.Show($"Фильм {selectedFilm.name_film} успешно удален");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось удалить фильм, причина - {ex.Message}");
                    }
                }
                
            }
            else
            {
                MessageBox.Show("Сначала выберите фильм для удаления");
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

        private void FilmsGrid_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.OriginalSource is DependencyObject depObj)
            {
                var row = FindParent<DataGridRow>(depObj);

                if (row != null && row.Item is Film selectedFilm)
                {
                    AddAndEditFilmWindow editFilm = new AddAndEditFilmWindow(false, selectedFilm);
                    editFilm.ShowDialog();

                    if (editFilm.ResultFilm != null)
                    {
                        FilmsGrid.Items.Refresh();
                    }
                }
            }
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
