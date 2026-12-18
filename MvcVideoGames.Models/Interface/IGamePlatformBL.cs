
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePlatformBL
    {

    #region IGamePlatformBL

    IEnumerable<GamePlatform>GetGamePlatforms();

    GamePlatform GetGamePlatformById(int gamePlatformId);

    bool InsertGamePlatform(GamePlatform gamePlatform);

    bool UpdateGamePlatform(GamePlatform gamePlatform);

    bool DeleteGamePlatform(int gamePlatformId,GamePlatform gamePlatform);

    Dictionary<string,string> GamePlatformIsValid(GamePlatform gamePlatform);

    #endregion
    }
  

    }
  