using DiaryApp.Data.Books;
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
        private void butAddNewBook_Click(object sender, RoutedEventArgs e)
        {
            AddAndEditBookWindow addNewBook = new AddAndEditBookWindow(true);

            addNewBook.ShowDialog();
            if (addNewBook.ResultBook != null)
            {
                books.Add(addNewBook.ResultBook);
            }
        }


        private void BooksGrid_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.OriginalSource is DependencyObject depObj)
            {
                var row = FindParent<DataGridRow>(depObj);

                if (row != null && row.Item is Book selectedBook)
                {
                    AddAndEditBookWindow editBook = new AddAndEditBookWindow(false, selectedBook);
                    editBook.ShowDialog();

                    if (editBook.ResultBook != null)
                    {
                        BooksGrid.Items.Refresh();
                    }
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
