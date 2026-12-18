
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePublisherRepository
    {

    #region IGamePublisherRepository

    IEnumerable<GamePublisher>GetGamePublishers();

    GamePublisher GetGamePublisherById(int gamePublisherId);

    GamePublisher InsertGamePublisher(GamePublisher gamePublisher);

    GamePublisher UpdateGamePublisher(GamePublisher gamePublisher);

    GamePublisher DeleteGamePublisher(int gamePublisherId,GamePublisher gamePublisher);

    #endregion
    }
  

    }
  