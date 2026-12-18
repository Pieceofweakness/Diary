using DiaryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace DiaryApp.Data.Books
{
    public class BooksRepository: IBooksRepository
    {

        private readonly MainConnection db;

        public BooksRepository() : this(new MainConnection()) { }
        public BooksRepository(MainConnection db) { this.db = db; }

        public List<Book> GetAllBooks()
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                return conn.Query<Book>("SELECT * FROM books").ToList();
            }
        }


        public bool AddBook(Book book)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO books(name_book,author,start,finish,status,grade,note)
                             VALUES (@name_book,@author,@start,@finish,@status,@grade,@note)
                             RETURNING id_book";

                
                int newId = conn.ExecuteScalar<int>(sql, new
                {
                    book.name_book,
                    book.author,
                    book.start,
                    book.finish,
                    book.status,
                    book.grade,
                    book.note
                });

                book.id_book = newId;


                return newId > 0;
            }
        }

        public bool UpdateBook(Book book)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE books set
                             name_book = @name_book,
                             author = @author,
                             start = @start,
                             finish = @finish,
                             status = @status,
                             grade = @grade,
                             note = @note
                            WHERE id_book = @id_book";
                return conn.Execute(sql, book) > 0;
            }
        }

        public bool DeleteBook(Book book)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"DELETE FROM books
                             WHERE id_book = @id_book";
                return conn.Execute(sql, book) > 0;
            }
        }



    }
}
