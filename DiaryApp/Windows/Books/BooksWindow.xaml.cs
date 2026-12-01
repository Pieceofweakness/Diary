using DiaryApp.Data.Books;
using DiaryApp.Data.Films;
using DiaryApp.Models;
using DiaryApp.Windows.Books;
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

namespace DiaryApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для BooksWindow.xaml
    /// </summary>
    public partial class BooksWindow : Window
    {
        private BooksRepository booksRepository;
        private ObservableCollection<Book> books;


        public BooksWindow()
        {
            InitializeComponent();
            booksRepository = new BooksRepository();
            books = new ObservableCollection<Book>(booksRepository.GetAllBooks());
            BooksGrid.ItemsSource = books;

        }
        private void Window_Closed(object sender, EventArgs e)
        {
            StartWindow startWindow = new StartWindow();
            startWindow.Show();
        }

        private void butAddNewBook_Click(object sender, RoutedEventArgs e)
        {
            AddAndEditBookWindow addNewBook = new AddAndEditBookWindow(true);

            addNewBook.ShowDialog();
            if (addNewBook.ResultBook != null)
            {
                books.Add(addNewBook.ResultBook);
            }
        }

        private void butEditBook_Click(object sender, RoutedEventArgs e)
        {
            if(BooksGrid.SelectedItem is Book selectedBook)
            {
                AddAndEditBookWindow editBook = new AddAndEditBookWindow(false, selectedBook);
                editBook.ShowDialog();

                if (editBook.ResultBook != null)
                {
                    BooksGrid.Items.Refresh();
                }
            }
        }

        private void butDeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Book selectedBook)
            {
                var acceptWindow = MessageBox.Show($"Вы уверены в удалении книги {selectedBook.name_book}?", "Подтверждение: ", MessageBoxButton.YesNo);
                
                if (acceptWindow == MessageBoxResult.Yes)
                {
                    try
                    {
                        bool success = booksRepository.DeleteBook(selectedBook);
                        if (success)
                        {
                            books.Remove(selectedBook);
                            MessageBox.Show($"Книга {selectedBook.name_book} успешно удалена");
                        }
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show($"Не удалось удалить книгу, причина - {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите книгу для удаления");
            }
        }
    }
}
