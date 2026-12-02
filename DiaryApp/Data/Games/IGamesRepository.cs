using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DiaryApp.Models;

namespace DiaryApp.Data.Games
{
    public interface IGamesRepository
    {
        List<Game> GetAllGames();
        bool AddGame(Game game);
        bool UpdateGame(Game game);
        bool DeleteGame(Game game);
    }
}
