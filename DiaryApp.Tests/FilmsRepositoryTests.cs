using DiaryApp.Data.Films;
using DiaryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryApp.Tests
{
    public class FilmsRepositoryTests : IDisposable
    {
        private readonly TestDatabase _db;
        private readonly FilmsRepository _filmsRepository;

        public FilmsRepositoryTests()
        {
            _db = new TestDatabase();
            _filmsRepository = new FilmsRepository(_db.Connection);
        }

        public void Dispose() => _db.Dispose();

        private static Film NewFilm(string name = "Тестовый фильм") => new Film
        {
            name_film = name,
            director = "Режиссёр",
            start = new DateOnly(2024, 1, 1),
            finish = null,
            status = "planned",
            grade = 4.5f,
            note = "заметка"
        };

        [Fact]
        public void GetAllFilms_InitiallyEmpty()
        {
            var result = _filmsRepository.GetAllFilms();
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void AddFilm_ReturnsTrue_AndSetsId()
        {
            var film = NewFilm();

            var result = _filmsRepository.AddFilm(film);

            Assert.True(result);
            Assert.True(film.id_film > 0);
        }

        [Fact]
        public void AddFilm_Then_GetAllFilms_ReturnsAllFields()
        {
            var film = NewFilm("Матрица");
            film.director = "Вачовски";
            film.start = new DateOnly(2024, 4, 10);
            film.finish = new DateOnly(2024, 8, 1);
            film.status = "watched";
            film.grade = 5.0f;
            film.note = "шедевр";

            _filmsRepository.AddFilm(film);

            var stored = Assert.Single(_filmsRepository.GetAllFilms());
            Assert.Equal("Матрица", stored.name_film);
            Assert.Equal("Вачовски", stored.director);
            Assert.Equal(new DateOnly(2024, 4, 10), stored.start);
            Assert.Equal(new DateOnly(2024, 8, 1), stored.finish);
            Assert.Equal("watched", stored.status);
            Assert.Equal(5.0f, stored.grade);
            Assert.Equal("шедевр", stored.note);
        }

        [Fact]
        public void UpdateFilm_ChangesFields()
        {
            var film = NewFilm("Старое");
            _filmsRepository.AddFilm(film);

            film.name_film = "Новое";
            film.director = "Другой режиссёр";
            film.status = "watched";
            film.grade = 4.0f;

            var result = _filmsRepository.UpdateFilm(film);

            Assert.True(result);

            var stored = Assert.Single(_filmsRepository.GetAllFilms());
            Assert.Equal("Новое", stored.name_film);
            Assert.Equal("watched", stored.status);
            Assert.Equal("Другой режиссёр", stored.director);
            Assert.Equal(4.0f, stored.grade);
        }

        [Fact]
        public void DeleteFilm_RemovesIt()
        {
            var film = NewFilm();
            _filmsRepository.AddFilm(film);

            var result = _filmsRepository.DeleteFilm(film);

            Assert.True(result);
            Assert.Empty(_filmsRepository.GetAllFilms());
        }

        [Fact]
        public void DeleteFilm_NonExistent_ReturnsFalse()
        {
            var ghost = NewFilm();
            ghost.id_film = 9999;

            Assert.False(_filmsRepository.DeleteFilm(ghost));
        }
    }
}
