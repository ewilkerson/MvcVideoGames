
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminGamePublisherLogBL:IGamePublisherLogBL
    {

    #region AdminGamePublisherLogBL

    private readonly IGamePublisherLogRepository _context;

    public AdminGamePublisherLogBL(IGamePublisherLogRepository context)
    {
    this._context = context;
    }

    public IEnumerable<GamePublisherLog>
    GetGamePublisherLogs()
    {
    return this._context.GetGamePublisherLogs();
    }

    public GamePublisherLog GetGamePublisherLogById(int gamePublisherLogID)
    {
    return this._context.GetGamePublisherLogById(gamePublisherLogID);
    }

    public bool InsertGamePublisherLog(GamePublisherLog gamePublisherLog)
    {

    Dictionary<string, string> isVal = GamePublisherLogIsValid(gamePublisherLog);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertGamePublisherLog(gamePublisherLog);
    }
    return val;
    }

    public bool UpdateGamePublisherLog(GamePublisherLog gamePublisherLog)
    {
    Dictionary<string, string> isVal = GamePublisherLogIsValid(gamePublisherLog);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateGamePublisherLog(gamePublisherLog);
    }
    return val;
    }

    public bool DeleteGamePublisherLog(int gamePublisherLogID, GamePublisherLog gamePublisherLog)
    {

    bool val = gamePublisherLogID != 0;

    if(val)
    {
    this._context.DeleteGamePublisherLog(gamePublisherLogID, gamePublisherLog);
    }
    return val;
    }

    public Dictionary<string,string>GamePublisherLogIsValid(GamePublisherLog gamePublisherLog)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (gamePublisherLog != null){
    
    if (gamePublisherLog.GamePublisherLogID == 0)
    {
    isVal.Add("GamePublisherLogID", "Game Publisher Log ID cannot be zero.");
    }
  

    if (gamePublisherLog.GamePublisherId == 0)
    {
    isVal.Add("GamePublisherId", "Game Publisher Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(gamePublisherLog.LogMessage))
    {
    isVal.Add("LogMessage", "Log Message cannot be null or empty or only have white space.");
    }
  

    } else
    {
    isVal.Add("gamePublisherLog", "gamePublisherLog cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  