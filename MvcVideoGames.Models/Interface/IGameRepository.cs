
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGameRepository
    {

    #region IGameRepository

    IEnumerable<Game>GetGames();

    Game GetGameById(int gameId);

    Game InsertGame(Game game);

    Game UpdateGame(Game game);

    Game DeleteGame(int gameId,Game game);

    #endregion
    }
  

    }
  