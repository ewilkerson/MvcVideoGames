
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePublisherBL
    {

    #region IGamePublisherBL

    IEnumerable<GamePublisher>GetGamePublishers();

    GamePublisher GetGamePublisherById(int gamePublisherId);

    bool InsertGamePublisher(GamePublisher gamePublisher);

    bool UpdateGamePublisher(GamePublisher gamePublisher);

    bool DeleteGamePublisher(int gamePublisherId,GamePublisher gamePublisher);

    Dictionary<string,string> GamePublisherIsValid(GamePublisher gamePublisher);

    #endregion
    }
  

    }
  