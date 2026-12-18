
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGamePublisherApproveBL
    {

    #region IGamePublisherApproveBL

    IEnumerable<GamePublisherApprove>GetGamePublisherApproves();

    GamePublisherApprove GetGamePublisherApproveById(int gamePublisherApproveID);

    bool InsertGamePublisherApprove(GamePublisherApprove gamePublisherApprove);

    bool UpdateGamePublisherApprove(GamePublisherApprove gamePublisherApprove);

    bool DeleteGamePublisherApprove(int gamePublisherApproveID,GamePublisherApprove gamePublisherApprove);

    Dictionary<string,string> GamePublisherApproveIsValid(GamePublisherApprove gamePublisherApprove);

    #endregion
    }
  

    }
  