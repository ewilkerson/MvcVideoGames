
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGameBL
    {

    #region IGameBL

    IEnumerable<Game>GetGames();

    Game GetGameById(int gameId);

    bool InsertGame(Game game);

    bool UpdateGame(Game game);

    bool DeleteGame(int gameId,Game game);

    Dictionary<string,string> GameIsValid(Game game);

    #endregion
    }
  

    }
  