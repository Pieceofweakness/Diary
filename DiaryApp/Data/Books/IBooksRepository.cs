using DiaryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryApp.Data.Books
{
    public interface IBooksRepository
    {
        List<Book> GetAllBooks();
        bool AddBook(Book book);
        bool UpdateBook(Book book);
        bool DeleteBook(Book book);


    }
}
