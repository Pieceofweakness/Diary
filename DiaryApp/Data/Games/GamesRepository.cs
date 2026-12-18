using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DiaryApp.Models;
using Dapper;

namespace DiaryApp.Data.Games
{
    public class GamesRepository : IGamesRepository
    {
        private readonly MainConnection db;

        public GamesRepository() : this(new MainConnection()) { }
        public GamesRepository(MainConnection db) { this.db = db; }


        public List<Game> GetAllGames()
        {
            using(var conn = db.GetConnection())
            {
                conn.Open();
                return conn.Query<Game>("SELECT * FROM games").ToList();

            }
        }

        public bool AddGame(Game game)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO games(name_game,studio,start,finish,status,grade,note)
                             VALUES (@name_game,@studio,@start,@finish,@status,@grade,@note)
                             RETURNING id_game";

                
                int newId = conn.ExecuteScalar<int>(sql, new
                {
                    game.name_game,
                    game.studio,
                    game.start,
                    game.finish,
                    game.status,
                    game.grade,
                    game.note
                });

                game.id_game = newId;


                return newId > 0;
            }
        }

        public bool UpdateGame(Game game)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE games set
                             name_game = @name_game,
                             studio = @studio,
                             start = @start,
                             finish = @finish,
                             status = @status,
                             grade = @grade,
                             note = @note
                            WHERE id_game = @id_game";
                return conn.Execute(sql, game) > 0;
            }
        }

        public bool DeleteGame(Game game)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"DELETE FROM games
                             WHERE id_game = @id_game";
                return conn.Execute(sql, game) > 0;
            }
        }



    }
}
