
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePublisherApproveRepository
    {

    #region IGamePublisherApproveRepository

    IEnumerable<GamePublisherApprove>GetGamePublisherApproves();

    GamePublisherApprove GetGamePublisherApproveById(int gamePublisherApproveID);

    GamePublisherApprove InsertGamePublisherApprove(GamePublisherApprove gamePublisherApprove);

    GamePublisherApprove UpdateGamePublisherApprove(GamePublisherApprove gamePublisherApprove);

    GamePublisherApprove DeleteGamePublisherApprove(int gamePublisherApproveID,GamePublisherApprove gamePublisherApprove);

    #endregion
    }
  

    }
  