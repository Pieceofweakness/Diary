using DiaryApp.Data;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryApp.Tests
{
    public class TestDatabase: IDisposable
    {
        public string DbPath { get; }
        public MainConnection Connection { get; }


        public TestDatabase()
        {
            DbPath = Path.Combine(Path.GetTempPath(), $"diary_test_{Guid.NewGuid():N}.db");

            Connection = new MainConnection(DbPath);

            new DatabaseInitializer(Connection).Initialize();

        }

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(DbPath))
                File.Delete(DbPath);
        }


    }
}
