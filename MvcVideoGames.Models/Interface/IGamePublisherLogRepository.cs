
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePublisherLogRepository
    {

    #region IGamePublisherLogRepository

    IEnumerable<GamePublisherLog>GetGamePublisherLogs();

    GamePublisherLog GetGamePublisherLogById(int gamePublisherLogID);

    GamePublisherLog InsertGamePublisherLog(GamePublisherLog gamePublisherLog);

    GamePublisherLog UpdateGamePublisherLog(GamePublisherLog gamePublisherLog);

    GamePublisherLog DeleteGamePublisherLog(int gamePublisherLogID,GamePublisherLog gamePublisherLog);

    #endregion
    }
  

    }
  