using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DiaryApp.Data.Books;
using DiaryApp.Models;
using Xunit;


namespace DiaryApp.Tests
{
    public class BooksRepositoryTests : IDisposable
    {
        private readonly TestDatabase _db;
        private readonly BooksRepository _booksRepository;

        public BooksRepositoryTests()
        {
            _db = new TestDatabase();
            _booksRepository = new BooksRepository(_db.Connection);
        }

        public void Dispose() => _db.Dispose();


        private Book NewBook(string name = "Тестовая книга") => new Book
        {
            name_book = name,
            author = "Автор",
            start = new DateOnly(2024, 1, 1),
            finish = null,
            status = "reading",
            grade = 4.5,
            note = "заметка"
        };


        [Fact]
        public void GetAllBooks_InitiallyEmpty()
        {
            var result = _booksRepository.GetAllBooks();
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void AddBook_ReturnsTrue_AndSetsId()
        {
            var book = NewBook();

            var result = _booksRepository.AddBook(book);

            Assert.True(result);
            Assert.True(book.id_book > 0);
        }

        [Fact]
        public void AddBook_Then_GetAllBooks_ReturnsAllFields()
        {
            var book = NewBook("Война и мир");
            book.author = "Толстой";
            book.start = new DateOnly(2024, 3, 15);
            book.finish = new DateOnly(2024, 6, 20);
            book.status = "finished";
            book.grade = 5.0;
            book.note = "отличная книга";

            _booksRepository.AddBook(book);

            var stored = Assert.Single(_booksRepository.GetAllBooks());
            Assert.Equal("Война и мир", stored.name_book);
            Assert.Equal("Толстой", stored.author);
            Assert.Equal(new DateOnly(2024, 3, 15), stored.start);
            Assert.Equal(new DateOnly(2024, 6, 20), stored.finish);
            Assert.Equal("finished", stored.status);
            Assert.Equal(5.0, stored.grade);
            Assert.Equal("отличная книга", stored.note);
        }


        [Fact]
        public void UpdateBook_ChangesFields()
        {
            var book = NewBook("Старое имя");
            _booksRepository.AddBook(book);

            book.name_book = "Новое имя";
            book.status = "finished";
            book.finish = new DateOnly(2024, 12, 31);
            book.grade = 5.0;

            var result = _booksRepository.UpdateBook(book);

            Assert.True(result);

            var stored = Assert.Single(_booksRepository.GetAllBooks());
            Assert.Equal("Новое имя", stored.name_book);
            Assert.Equal("finished", stored.status);
            Assert.Equal(new DateOnly(2024, 12, 31), stored.finish);
            Assert.Equal(5.0, stored.grade);
        }

        [Fact]
        public void DeleteBook_RemovesIt()
        {
            var book = NewBook();
            _booksRepository.AddBook(book);

            var result = _booksRepository.DeleteBook(book);

            Assert.True(result);
            Assert.Empty(_booksRepository.GetAllBooks());
        }

        [Fact]
        public void DeleteBook_NonExistent_ReturnsFalse()
        {
            var ghost = NewBook();
            ghost.id_book = 9999;

            Assert.False(_booksRepository.DeleteBook(ghost));
        }

    }
}
