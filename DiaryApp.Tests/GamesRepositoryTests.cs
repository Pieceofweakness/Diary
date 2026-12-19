using DiaryApp.Data.Games;
using DiaryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryApp.Tests
{
    public class GamesRepositoryTests: IDisposable
    {
        private readonly TestDatabase _db;
        private readonly GamesRepository _gamesRepository;

        public GamesRepositoryTests()
        {
            _db = new TestDatabase();
            _gamesRepository = new GamesRepository(_db.Connection);
        }

        public void Dispose() => _db.Dispose();

        private static Game NewGame(string name = "Тестовая игра") => new Game
        {
            name_game = name,
            studio = "Студия",
            start = new DateOnly(2024, 1, 1),
            finish = null,
            status = "playing",
            grade = 4.5,
            note = "заметка"
        };


        [Fact]
        public void GetAllGames_InitiallyEmpty()
        {
            var result = _gamesRepository.GetAllGames();
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void AddGame_ReturnsTrue_AndSetsId()
        {
            var game = NewGame();

            var result = _gamesRepository.AddGame(game);

            Assert.True(result);
            Assert.True(game.id_game > 0);
        }

        [Fact]
        public void AddGame_Then_GetAllGames_ReturnsAllFields()
        {
            var game = NewGame("Ведьмак 3");
            game.studio = "CD Projekt Red";
            game.start = new DateOnly(2024, 4, 10);
            game.finish = new DateOnly(2024, 8, 1);
            game.status = "completed";
            game.grade = 5.0;
            game.note = "шедевр";

            _gamesRepository.AddGame(game);

            var stored = Assert.Single(_gamesRepository.GetAllGames());
            Assert.Equal("Ведьмак 3", stored.name_game);
            Assert.Equal("CD Projekt Red", stored.studio);
            Assert.Equal(new DateOnly(2024, 4, 10), stored.start);
            Assert.Equal(new DateOnly(2024, 8, 1), stored.finish);
            Assert.Equal("completed", stored.status);
            Assert.Equal(5.0, stored.grade);
            Assert.Equal("шедевр", stored.note);
        }


        [Fact]
        public void UpdateGame_ChangesFields()
        {
            var game = NewGame("Старое");
            _gamesRepository.AddGame(game);

            game.name_game = "Новое";
            game.studio = "Другая студия";
            game.status = "completed";
            game.grade = 4.0;

            var result = _gamesRepository.UpdateGame(game);

            Assert.True(result);

            var stored = Assert.Single(_gamesRepository.GetAllGames());
            Assert.Equal("Новое", stored.name_game);
            Assert.Equal("completed", stored.status);
            Assert.Equal("Другая студия", stored.studio);
            Assert.Equal(4.0, stored.grade);
        }

        [Fact]
        public void DeleteGame_RemovesIt()
        {
            var game = NewGame();
            _gamesRepository.AddGame(game);

            var result = _gamesRepository.DeleteGame(game);

            Assert.True(result);
            Assert.Empty(_gamesRepository.GetAllGames());
        }

        [Fact]
        public void DeleteGame_NonExistent_ReturnsFalse()
        {
            var ghost = NewGame();
            ghost.id_game = 9999;

            Assert.False(_gamesRepository.DeleteGame(ghost));
        }





    }
}
