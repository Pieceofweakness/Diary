using DiaryApp.Data.Books;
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

namespace DiaryApp.Windows.Books
{
    /// <summary>
    /// Логика взаимодействия для AddAndEditBookWindow.xaml
    /// </summary>
    public partial class AddAndEditBookWindow : Window
    {
        public string bookName;
        public string authorBook;
        public DateOnly? startBook;
        public DateOnly? finishBook;
        public string statusBook;
        public float gradeBook;
        public string noteBook;
        public Book ResultBook { get; private set; }

        private BooksRepository booksRepository;
        private Book editingBook = null;


        public AddAndEditBookWindow(bool newBook, Book bookToEdit = null)
        {
            InitializeComponent();
            booksRepository = new BooksRepository();
            editingBook = bookToEdit;

            if (newBook)
            {
                Title = "Добавление новой книги";
                butAddOrSave.Content = "Добавить";
            }
            else
            {
                Title = "Редактировать книгу";
                butAddOrSave.Content = "Изменить";

                if (editingBook != null)
                {
                    LoadDataForEdit();
                }
            }


        }
        //Логика кнопок
        private void butAddOrSave_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            statusBook = GetEnglishStatus(statusBook);

            if (!ValidateData()) return;


            if (!ValidateData()) return;


            if (editingBook != null)
            {
                editingBook.name_book = bookName;
                editingBook.author = authorBook;
                editingBook.start = startBook;
                editingBook.finish = finishBook;
                editingBook.status = statusBook;
                editingBook.grade = gradeBook;
                editingBook.note = noteBook;

                try
                {
                    bool result = booksRepository.UpdateBook(editingBook);

                    if (result)
                    {
                        MessageBox.Show($"Книга {editingBook.name_book} отредактирована");
                        ResultBook = editingBook;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось отредактировать книгу - {ex.Message}");
                }

            }
            else
            {
                var book = new Book
                {
                    name_book = bookName,
                    author = authorBook,
                    start = startBook,
                    finish = finishBook,
                    status = statusBook,
                    grade = gradeBook,
                    note = noteBook,

                };

                try
                {
                    bool result = booksRepository.AddBook(book);

                    if (result)
                    {
                        MessageBox.Show("Новая книга успешно добавлена");
                        ResultBook = book;
                        this.Close();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось добавить книгу - {ex.Message}");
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
            bookName = txtNameBook.Text;
            authorBook = txtAuthorBook.Text;
            if (dateStartBook.SelectedDate.HasValue)
                startBook = DateOnly.FromDateTime(dateStartBook.SelectedDate.Value);
            else
                startBook = null;

            if (dateFinishBook.SelectedDate.HasValue)
                finishBook = DateOnly.FromDateTime(dateFinishBook.SelectedDate.Value);
            else
                finishBook = null;

            if (cmbStatusBook.SelectedItem is ComboBoxItem selectedLayout)
            {
                statusBook = selectedLayout.Content.ToString();
            }
            else
            {
                statusBook = cmbStatusBook.Text;
            }

            gradeBook = (float)slidGradeBook.Value;
            noteBook = txtNoteBook.Text;
        }

        private void LoadDataForEdit()
        {
            txtNameBook.Text = editingBook.name_book;
            txtAuthorBook.Text = editingBook.author;
            if (editingBook.start.HasValue)
                dateStartBook.SelectedDate = editingBook.start.Value.ToDateTime(TimeOnly.MinValue);
            if (editingBook.finish.HasValue)
                dateFinishBook.SelectedDate = editingBook.finish.Value.ToDateTime(TimeOnly.MinValue);

            string russianStatus = GetRussianStatus(editingBook.status);

            foreach(ComboBoxItem item in cmbStatusBook.Items)
            {
                if (item.Content.ToString() == russianStatus)
                {
                    cmbStatusBook.SelectedItem = item;
                    break;
                }
            }

            txtNoteBook.Text = editingBook.note;
            slidGradeBook.Value = editingBook.grade;

            
        }


        //Проверка корректности
        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(bookName))
            {
                MessageBox.Show("Введите название книги");
                return false;
            }

            if (startBook == null)
            {
                MessageBox.Show("Введите начало прочтения книги");
                return false;
            }

            if (startBook > finishBook)
            {
                MessageBox.Show("Начало не может быть больше конца");
                return false;
            }

            if (statusBook == "Undefinded")
            {
                MessageBox.Show("Выберите статус книги");
                return false;
            }

            if (gradeBook < 0)
            {
                MessageBox.Show("Введите оценку книги");
                return false;
            }
            return true;
        }


        //Работа со статусами
        private string GetRussianStatus(string status)
        {
            switch (status)
            {
                case "active":
                    return "В процессе";
                case "droped":
                    return "Брошена";
                case "finished":
                    return "Завершена";
                default:
                    return "Undefinded";
            }
        }

        private string GetEnglishStatus(string status)
        {
            switch (status)
            {
                case "В процессе":
                    return "active";
                case "Брошена":
                    return "droped";
                case "Завершена":
                    return "finished";
                default:
                    return "Undefinded";
            }
        }

    }
}
