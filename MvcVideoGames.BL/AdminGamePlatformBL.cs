
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminGamePlatformBL:IGamePlatformBL
    {

    #region AdminGamePlatformBL

    private readonly IGamePlatformRepository _context;

    public AdminGamePlatformBL(IGamePlatformRepository context)
    {
    this._context = context;
    }

    public IEnumerable<GamePlatform>
    GetGamePlatforms()
    {
    return this._context.GetGamePlatforms();
    }

    public GamePlatform GetGamePlatformById(int gamePlatformId)
    {
    return this._context.GetGamePlatformById(gamePlatformId);
    }

    public bool InsertGamePlatform(GamePlatform gamePlatform)
    {

    Dictionary<string, string> isVal = GamePlatformIsValid(gamePlatform);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertGamePlatform(gamePlatform);
    }
    return val;
    }

    public bool UpdateGamePlatform(GamePlatform gamePlatform)
    {
    Dictionary<string, string> isVal = GamePlatformIsValid(gamePlatform);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateGamePlatform(gamePlatform);
    }
    return val;
    }

    public bool DeleteGamePlatform(int gamePlatformId, GamePlatform gamePlatform)
    {

    bool val = gamePlatformId != 0;

    if(val)
    {
    this._context.DeleteGamePlatform(gamePlatformId, gamePlatform);
    }
    return val;
    }

    public Dictionary<string,string>GamePlatformIsValid(GamePlatform gamePlatform)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (gamePlatform != null){
    
    if (gamePlatform.GamePlatformId == 0)
    {
    isVal.Add("GamePlatformId", "Game Platform Id cannot be zero.");
    }
  

    if (gamePlatform.Game_publisher_id == 0)
    {
    isVal.Add("Game_publisher_id", "Game publisher id cannot be zero.");
    }
  

    if (gamePlatform.Platform_id == 0)
    {
    isVal.Add("Platform_id", "Platform id cannot be zero.");
    }
  

    if (gamePlatform.Release_year == 0)
    {
    isVal.Add("Release_year", "Release year cannot be zero.");
    }
  


    } else
    {
    isVal.Add("gamePlatform", "gamePlatform cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  