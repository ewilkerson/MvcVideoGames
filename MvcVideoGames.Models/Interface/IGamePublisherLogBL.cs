
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePublisherLogBL
    {

    #region IGamePublisherLogBL

    IEnumerable<GamePublisherLog>GetGamePublisherLogs();

    GamePublisherLog GetGamePublisherLogById(int gamePublisherLogID);

    bool InsertGamePublisherLog(GamePublisherLog gamePublisherLog);

    bool UpdateGamePublisherLog(GamePublisherLog gamePublisherLog);

    bool DeleteGamePublisherLog(int gamePublisherLogID,GamePublisherLog gamePublisherLog);

    Dictionary<string,string> GamePublisherLogIsValid(GamePublisherLog gamePublisherLog);

    #endregion
    }
  

    }
  