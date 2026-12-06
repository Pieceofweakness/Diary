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
                txtTitle.Text = "Новая книга";
                butAddOrSave.Content = "Добавить";
            }
            else
            {
                Title = "Редактировать книгу";
                txtTitle.Text = "Редактирование";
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
            string bookName = txtNameBook.Text;
            string authorBook = txtAuthorBook.Text;
            DateOnly? startBook = dateStartBook.SelectedDate.HasValue ? DateOnly.FromDateTime(dateStartBook.SelectedDate.Value) : null;
            DateOnly? finishBook = dateFinishBook.SelectedDate.HasValue ? DateOnly.FromDateTime(dateFinishBook.SelectedDate.Value) : null;
            string statusBook = (cmbStatusBook.SelectedItem as ComboBoxItem)?.Content.ToString() ?? cmbStatusBook.Text;
            float gradeBook = (float)slidGradeBook.Value;
            string noteBook = txtNoteBook.Text;



            if (!ValidateData(bookName, startBook, finishBook, statusBook)) return;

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


        //Заполнение полей для редактирования
        private void LoadDataForEdit()
        {
            txtNameBook.Text = editingBook.name_book;
            txtAuthorBook.Text = editingBook.author;
            if (editingBook.start.HasValue)
                dateStartBook.SelectedDate = editingBook.start.Value.ToDateTime(TimeOnly.MinValue);
            if (editingBook.finish.HasValue)
                dateFinishBook.SelectedDate = editingBook.finish.Value.ToDateTime(TimeOnly.MinValue);


            foreach(ComboBoxItem item in cmbStatusBook.Items)
            {
                if (item.Content.ToString() == editingBook.status)
                {
                    cmbStatusBook.SelectedItem = item;
                    break;
                }
            }

            txtNoteBook.Text = editingBook.note;
            slidGradeBook.Value = editingBook.grade;

            
        }


        //Проверка корректности
        private bool ValidateData(string name, DateOnly? start, DateOnly? finish, string status)
        {
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название книги");
                return false;
            }

            if (start == null)
            {
                MessageBox.Show("Введите начало прочтения книги");
                return false;
            }

            if (start > finish)
            {
                MessageBox.Show("Начало не может быть больше конца");
                return false;
            }

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Выберите статус книги");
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
