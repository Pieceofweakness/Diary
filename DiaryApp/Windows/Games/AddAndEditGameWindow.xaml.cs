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
        public string gameName;
        public string studioGame;
        public DateOnly? startGame;
        public DateOnly? finishGame;
        public string statusGame;
        public float gradeGame;
        public string noteGame;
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
                butAddOrSave.Content = "Добавить";
            }
            else
            {
                Title = "Редактирование игры";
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
            LoadData();

            if (!ValidateData()) return;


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

        //Заполнение полей ввода для редактирования и наоборот
        private void LoadData()
        {
            gameName = txtNameGame.Text;
            studioGame = txtStudioGame.Text;

            if (dateStartGame.SelectedDate.HasValue)
                startGame = DateOnly.FromDateTime(dateStartGame.SelectedDate.Value);
            else
                startGame = null;

            if (dateFinishGame.SelectedDate.HasValue)
                startGame = DateOnly.FromDateTime(dateStartGame.SelectedDate.Value);
            else
                finishGame = null;


            if (cmbStatusGame.SelectedItem is ComboBoxItem selectedLayout)
            {
                statusGame = selectedLayout.Content.ToString();
            }
            else
            {
                statusGame = cmbStatusGame.Text;
            }

            
            gradeGame = (float)slidGradeGame.Value;
            noteGame = txtNoteGame.Text;



        }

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
        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(gameName))
            {
                MessageBox.Show("Введите название игры");
                return false;
            }

            if (startGame == null)
            {
                MessageBox.Show("Введите начало прохождения игры");
                return false;
            }

            if (startGame > finishGame)
            {
                MessageBox.Show("Начало не может быть больше конца");
                return false;
            }

            if (statusGame == "")
            {
                MessageBox.Show("Выберите статус игры");
                return false;
            }

            if (gradeGame < 0)
            {
                MessageBox.Show("Введите оценку игры");
                return false;
            }
            return true;
        }





    }
}
