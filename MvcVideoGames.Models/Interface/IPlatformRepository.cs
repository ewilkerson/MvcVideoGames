
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IPlatformRepository
    {

    #region IPlatformRepository

    IEnumerable<Platform>GetPlatforms();

    Platform GetPlatformById(int platformId);

    Platform InsertPlatform(Platform platform);

    Platform UpdatePlatform(Platform platform);

    Platform DeletePlatform(int platformId,Platform platform);

    #endregion
    }
  

    }
  