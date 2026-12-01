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
        private static readonly string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DiaryApp", "diary.db");

        public string connectionString = $"Data Source={dbPath}";


        public IDbConnection GetConnection()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath));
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
