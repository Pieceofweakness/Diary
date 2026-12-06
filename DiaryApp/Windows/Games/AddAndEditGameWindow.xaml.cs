using DiaryApp.Data.Books;
using DiaryApp.Data.Games;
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

namespace DiaryApp.Windows.Games
{
    /// <summary>
    /// Логика взаимодействия для AddAndEditGameWindow.xaml
    /// </summary>
    public partial class AddAndEditGameWindow : Window
    {
        
        public Game ResultGame { get; private set; }

        private GamesRepository gamesRepository;
        private Game editingGame = null;


        public AddAndEditGameWindow(bool newGame, Game gameToEdit = null)
        {
            InitializeComponent();
            gamesRepository = new GamesRepository();
            editingGame = gameToEdit;

            if (newGame)
            {
                Title = "Добавление новой игры";
                txtTitle.Text = "Новая игра";
                butAddOrSave.Content = "Добавить";
            }
            else
            {
                Title = "Редактирование игры";
                txtTitle.Text = "Редактирование";
                butAddOrSave.Content = "Изменить";

                if (editingGame != null)
                {
                    LoadDataForEdit();
                }
            }


        }

        //Логика кнопок
        private void butAddOrSave_Click(object sender, RoutedEventArgs e)
        {
            string gameName = txtNameGame.Text;
            string studioGame = txtStudioGame.Text;
            DateOnly? startGame = dateStartGame.SelectedDate.HasValue ? DateOnly.FromDateTime(dateStartGame.SelectedDate.Value) : null;
            DateOnly? finishGame = dateFinishGame.SelectedDate.HasValue ? DateOnly.FromDateTime(dateFinishGame.SelectedDate.Value) : null;
            string statusGame = (cmbStatusGame.SelectedItem as ComboBoxItem)?.Content.ToString() ?? cmbStatusGame.Text;
            float gradeGame = (float)slidGradeGame.Value;
            string noteGame = txtNoteGame.Text;

            if (!ValidateData(gameName, startGame, finishGame, statusGame)) return;


            if (editingGame != null)
            {
                editingGame.name_game = gameName;
                editingGame.studio = studioGame;
                editingGame.start = startGame;
                editingGame.finish = finishGame;
                editingGame.status = statusGame;
                editingGame.grade = gradeGame;
                editingGame.note = noteGame;

                try
                {
                    bool result = gamesRepository.UpdateGame(editingGame);

                    if (result)
                    {
                        MessageBox.Show($"Игры {editingGame.name_game} отредактирована");
                        ResultGame = editingGame;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось отредактировать игру - {ex.Message}");
                }
            }
            else
            {
                var game = new Game
                {
                    name_game = gameName,
                    studio = studioGame,
                    start = startGame,
                    finish = finishGame,
                    status = statusGame,
                    grade = gradeGame,
                    note = noteGame,

                };

                try
                {
                    bool result = gamesRepository.AddGame(game);

                    if (result)
                    {
                        MessageBox.Show("Новая игра успешно добавлена");
                        ResultGame = game;
                        this.Close();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось добавить игру - {ex.Message}");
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
            txtNameGame.Text = editingGame.name_game;
            txtStudioGame.Text = editingGame.studio;
            if (editingGame.start.HasValue)
                dateStartGame.SelectedDate = editingGame.start.Value.ToDateTime(TimeOnly.MinValue);
            if (editingGame.finish.HasValue)
                dateFinishGame.SelectedDate = editingGame.finish.Value.ToDateTime(TimeOnly.MinValue);

            foreach (ComboBoxItem item in cmbStatusGame.Items)
            {
                if (item.Content.ToString() == editingGame.status)
                {
                    cmbStatusGame.SelectedItem = item;
                    break;
                }
            }
            txtNoteGame.Text = editingGame.note;
            slidGradeGame.Value = editingGame.grade;

        
        
        
        }


        //Проверка корректности
        private bool ValidateData(string name, DateOnly? start, DateOnly? finish, string status)
        {
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название игры");
                return false;
            }

            if (start == null)
            {
                MessageBox.Show("Введите начало прохождения игры");
                return false;
            }

            if (start > finish)
            {
                MessageBox.Show("Начало не может быть больше конца");
                return false;
            }

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Выберите статус игры");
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
