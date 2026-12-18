using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryApp.Data
{
    public class DatabaseInitializer
    {
        private readonly MainConnection mainConnection;

        public DatabaseInitializer() : this(new MainConnection()) { }
        public DatabaseInitializer(MainConnection mainConnection) { this.mainConnection = mainConnection; }


        public void Initialize()
        {

            using (var conn = mainConnection.GetConnection())
            {
                conn.Open();

                conn.Execute(@"
                    CREATE TABLE IF NOT EXISTS books (
                        id_book INTEGER PRIMARY KEY AUTOINCREMENT,
                        name_book TEXT NOT NULL,
                        author TEXT,
                        start TEXT,
                        finish TEXT,
                        status TEXT,
                        grade REAL,
                        note TEXT
                    );");

                conn.Execute(@"
                    CREATE TABLE IF NOT EXISTS films (
                        id_film INTEGER PRIMARY KEY AUTOINCREMENT,
                        name_film TEXT NOT NULL,
                        director TEXT,
                        start TEXT,
                        finish TEXT,
                        status TEXT,
                        grade REAL,
                        note TEXT
                    );");

                conn.Execute(@"
                    CREATE TABLE IF NOT EXISTS games (
                        id_game INTEGER PRIMARY KEY AUTOINCREMENT,
                        name_game TEXT NOT NULL,
                        studio TEXT,
                        start TEXT,
                        finish TEXT,
                        status TEXT,
                        grade REAL,
                        note TEXT
                    );");



            }
        }
    }
}
