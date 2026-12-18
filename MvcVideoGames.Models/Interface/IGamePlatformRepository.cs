
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePlatformRepository
    {

    #region IGamePlatformRepository

    IEnumerable<GamePlatform>GetGamePlatforms();

    GamePlatform GetGamePlatformById(int gamePlatformId);

    GamePlatform InsertGamePlatform(GamePlatform gamePlatform);

    GamePlatform UpdateGamePlatform(GamePlatform gamePlatform);

    GamePlatform DeleteGamePlatform(int gamePlatformId,GamePlatform gamePlatform);

    #endregion
    }
  

    }
  