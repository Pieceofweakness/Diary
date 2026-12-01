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
        public string filmName;
        public string directorFilm;
        public DateOnly? startFilm;
        public DateOnly? finishFilm;
        public string statusFilm;
        public float gradeFilm;
        public string noteFilm;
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
                butAddOrSave.Content = "Добавить";
            }
            else
            {
                Title = "Редактирование фильма";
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
            LoadData();
            statusFilm = GetEnglishStatus(statusFilm);

            if (!ValidateData()) return;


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
        


        //Заполнение полей ввода для редактирования и наоборот
        private void LoadData()
        {
            filmName = txtNameFilm.Text;
            directorFilm = txtDirectorFilm.Text;
            if (dateStartFilm.SelectedDate.HasValue)
                startFilm = DateOnly.FromDateTime(dateStartFilm.SelectedDate.Value);
            else
                startFilm = null;

            if (dateFinishFilm.SelectedDate.HasValue)
                finishFilm = DateOnly.FromDateTime(dateFinishFilm.SelectedDate.Value);
            else
                finishFilm = null;

            if (cmbStatusFilm.SelectedItem is ComboBoxItem selectedLayout)
            {
                statusFilm = selectedLayout.Content.ToString();
            }
            else
            {
                statusFilm = cmbStatusFilm.Text;
            }

            gradeFilm = (float)slidGradeFilm.Value;
            noteFilm = txtNoteFilm.Text;

        }

        private void LoadDataForEdit()
        {
            txtNameFilm.Text = editingFilm.name_film;
            txtDirectorFilm.Text = editingFilm.director;
            if (editingFilm.start.HasValue)
                dateStartFilm.SelectedDate = editingFilm.start.Value.ToDateTime(TimeOnly.MinValue);

            if (editingFilm.finish.HasValue)
                dateFinishFilm.SelectedDate = editingFilm.finish.Value.ToDateTime(TimeOnly.MinValue);

            string russianStatus = GetRussianStatus(editingFilm.status);
            
            foreach (ComboBoxItem item in cmbStatusFilm.Items)
            {
                if (item.Content.ToString() == russianStatus)
                {
                    cmbStatusFilm.SelectedItem = item;
                    break;
                }
            }

            txtNoteFilm.Text = editingFilm.note;
            slidGradeFilm.Value = editingFilm.grade;

        }


        //Проверка корректности
        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(filmName))
            {
                MessageBox.Show("Введите название фильма");
                return false;
            }

            if (startFilm == null)
            {
                MessageBox.Show("Введите начало просмотра фильма");
                return false;
            }

            if (startFilm > finishFilm)
            {
                MessageBox.Show("Начало не может быть больше конца");
                return false;
            }

            if (statusFilm == "Undefinded")
            {
                MessageBox.Show("Выберите статус фильма");
                return false;
            }

            if (gradeFilm < 0)
            {
                MessageBox.Show("Введите оценку фильма");
                return false;
            }
            return true;
        }


        //Работа со статусами
        private string GetEnglishStatus(string status)
        {
            switch (status)
            {
                case "В процессе":
                    return "active";
                case "Брошен":
                    return "droped";
                case "Завершен":
                    return "finished";
                default:
                    return "Undefinded";
            }

        }

        private string GetRussianStatus(string status)
        {
            switch (status)
            {
                case "active":
                    return "В процессе";
                case "droped":
                    return "Брошен";
                case "finished":
                    return "Завершен";
                default:
                    return "Undefinded";
            }
        }



    }



}
