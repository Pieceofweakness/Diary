using System;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DiaryApp.Data
{
    public class MainConnection
    {
        private static readonly string defaultDbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DiaryApp", "diary.db");

        public string connectionString { get; }


        public MainConnection()
        {
            connectionString = $"Data Source={defaultDbPath}";
        }

        public MainConnection(string dbPath)
        {
            connectionString = $"Data Source={dbPath}";
        }



        public IDbConnection GetConnection()
        {
            if (!connectionString.Contains(":memory:"))
                Directory.CreateDirectory(Path.GetDirectoryName(defaultDbPath));
            return new SqliteConnection(connectionString);
        }

        public string Test()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return "LIKE";
                }
            }
            catch
            {
                return "DISLIKE";
            }
            
        }
    }

}
