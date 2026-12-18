
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IPlatformBL
    {

    #region IPlatformBL

    IEnumerable<Platform>GetPlatforms();

    Platform GetPlatformById(int platformId);

    bool InsertPlatform(Platform platform);

    bool UpdatePlatform(Platform platform);

    bool DeletePlatform(int platformId,Platform platform);

    Dictionary<string,string> PlatformIsValid(Platform platform);

    #endregion
    }
  

    }
  