using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DiaryApp.Models;

namespace DiaryApp.Data.Films
{
    public class FilmsRepository: IFilmsRepository
    {
        private readonly MainConnection db;

        public FilmsRepository() : this(new MainConnection()) { }
        public FilmsRepository(MainConnection db) { this.db = db; }


        public List<Film> GetAllFilms()
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT * FROM films";

                return conn.Query<Film>(sql).ToList();
            }
        }


        public bool AddFilm(Film film)
        {
            using(var conn = db.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO films(name_film,director,start,finish,status,grade,note)
                             VALUES (@name_film,@director,@start,@finish,@status,@grade,@note)
                             RETURNING id_film";

                
                int newId = conn.ExecuteScalar<int>(sql, new
                {
                    film.name_film,
                    film.director,
                    film.start,
                    film.finish,
                    film.status,
                    film.grade,
                    film.note
                });



                film.id_film = newId;

                return newId > 0;
            }
        }

        public bool UpdateFilm(Film film)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE films set
                             name_film = @name_film,
                             director = @director,
                             start = @start,
                             finish = @finish,
                             status = @status,
                             grade = @grade,
                             note = @note
                            WHERE id_film = @id_film";
                return conn.Execute(sql, film) > 0;
            }
        }

        public bool DeleteFilm(Film film)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"DELETE FROM films
                             WHERE id_film = @id_film";
                return conn.Execute(sql,film) > 0;
            }
        }


    }
}
