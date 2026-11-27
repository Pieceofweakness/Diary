using DiaryApp.Models;
using Npgsql;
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
        private readonly string connectionString = $"Host=localhost;Port=5432;Database=diaryDB;Username=postgres;Password=1234";

        public List<Book> GetAllBooks()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT * FROM books";

                return conn.Query<Book>(sql).ToList();
            }
        }


        public bool AddBook(Book book)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO books(name_book,author,start,finish,status,grade,note)
                             VALUES (@name_book,@author,@start,@finish,@status::status,@grade,@note)";

                var result = conn.Execute(sql, new
                {
                    book.name_book,
                    book.author,
                    book.start,
                    book.finish,
                    book.status,
                    book.grade,
                    book.note
                });

                return result > 0;
            }
        }

        public bool UpdateBook(Book book)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE books set
                             name_book = @name_book,
                             author = @author,
                             start = @start,
                             finish = @finish,
                             status = @status::status,
                             grade = @grade,
                             note = @note
                            WHERE id_book = @id_book";
                return conn.Execute(sql, book) > 0;
            }
        }

        public bool DeleteBook(Book book)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"DELETE FROM books
                             WHERE id_book = @id_book";
                return conn.Execute(sql, book) > 0;
            }
        }



    }
}
