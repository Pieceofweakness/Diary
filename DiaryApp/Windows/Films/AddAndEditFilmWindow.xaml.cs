using DiaryApp.Data.Films;
using DiaryApp.Models;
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

namespace DiaryApp.Windows.Films
{
    /// <summary>
    /// Логика взаимодействия для AddAndEditFilmWindow.xaml
    /// </summary>
    public partial class AddAndEditFilmWindow : Window
    {
        
        public Film ResultFilm { get; private set; }

        private FilmsRepository filmsRepository;
        private Film editingFilm = null;

        public AddAndEditFilmWindow(bool NewFilm, Film filmToEdit = null)
        {
            InitializeComponent();
            filmsRepository = new FilmsRepository();
            editingFilm = filmToEdit;


            if (NewFilm)
            {
                Title = "Добавление нового фильма";
                txtTitle.Text = "Новый фильм";
                butAddOrSave.Content = "Добавить";
            }
            else
            {
                Title = "Редактирование фильма";
                txtTitle.Text = "Редактирование";
                butAddOrSave.Content = "Изменить";

                if (editingFilm != null)
                {
                    LoadDataForEdit();
                }

            }

        }


        //Логика кнопок
        private void butAddOrSave_Click(object sender, RoutedEventArgs e)
        {
            string filmName = txtNameFilm.Text;
            string directorFilm = txtDirectorFilm.Text;
            DateOnly? startFilm = dateStartFilm.SelectedDate.HasValue ? DateOnly.FromDateTime(dateStartFilm.SelectedDate.Value) : null;
            DateOnly? finishFilm = dateFinishFilm.SelectedDate.HasValue ? DateOnly.FromDateTime(dateFinishFilm.SelectedDate.Value) : null;
            string statusFilm = (cmbStatusFilm.SelectedItem as ComboBoxItem)?.Content.ToString() ?? cmbStatusFilm.Text;
            float gradeFilm = (float)slidGradeFilm.Value;
            string noteFilm = txtNoteFilm.Text;


            if (!ValidateData(filmName, startFilm,finishFilm, statusFilm)) return;


            if (editingFilm != null)
            {
                editingFilm.name_film = filmName;
                editingFilm.director = directorFilm;
                editingFilm.start = startFilm;
                editingFilm.finish = finishFilm;
                editingFilm.status = statusFilm;
                editingFilm.grade = gradeFilm;
                editingFilm.note = noteFilm;

                try
                {
                    bool result = filmsRepository.UpdateFilm(editingFilm);

                    if (result)
                    {
                        MessageBox.Show($"Фильм {editingFilm.name_film} отредактирован");
                        ResultFilm = editingFilm;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось отредактировать фильм - {ex.Message}");
                }

            }
            else
            {
                var film = new Film
                {
                    name_film = filmName,
                    director = directorFilm,
                    start = startFilm,
                    finish = finishFilm,
                    status = statusFilm,
                    grade = gradeFilm,
                    note = noteFilm,
                };

                try
                {
                    bool result = filmsRepository.AddFilm(film);

                    if (result)
                    {
                        MessageBox.Show("Новый фильм успешно добавлен");
                        ResultFilm = film;
                        this.Close();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось добавить фильм - {ex.Message}");
                }
            }

        }

        private void butCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        


        //Заполнение полей для редактирования
        
        private void LoadDataForEdit()
        {
            txtNameFilm.Text = editingFilm.name_film;
            txtDirectorFilm.Text = editingFilm.director;
            if (editingFilm.start.HasValue)
                dateStartFilm.SelectedDate = editingFilm.start.Value.ToDateTime(TimeOnly.MinValue);

            if (editingFilm.finish.HasValue)
                dateFinishFilm.SelectedDate = editingFilm.finish.Value.ToDateTime(TimeOnly.MinValue);

            
            foreach (ComboBoxItem item in cmbStatusFilm.Items)
            {
                if (item.Content.ToString() == editingFilm.status)
                {
                    cmbStatusFilm.SelectedItem = item;
                    break;
                }
            }

            txtNoteFilm.Text = editingFilm.note;
            slidGradeFilm.Value = editingFilm.grade;

        }


        //Проверка корректности
        private bool ValidateData(string name, DateOnly? start, DateOnly? finish, string status)
        {
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название фильма");
                return false;
            }

            if (start == null)
            {
                MessageBox.Show("Введите начало просмотра фильма");
                return false;
            }

            if (start > finish)
            {
                MessageBox.Show("Начало не может быть больше конца");
                return false;
            }

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Выберите статус фильма");
                return false;
            }

            return true;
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
