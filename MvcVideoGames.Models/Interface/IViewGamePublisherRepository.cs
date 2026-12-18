
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IViewGamePublisherRepository
    {

    #region IViewGamePublisherRepository

    IEnumerable<ViewGamePublisher>GetViewGamePublishers(int userInfoID);

    IEnumerable<GamePublisherApprove> GetViewGamePublisherApprovesById(int gamePublisherId);

    IEnumerable<GamePublisherLog> GetViewGamePublisherLogsById(int gamePublisherId);

    IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID);

    ViewGamePublisher GetViewGamePublisherById(int gamePublisherId);

    ViewGamePublisher InsertViewGamePublisher(ViewGamePublisher viewGamePublisher);

    ViewGamePublisher UpdateViewGamePublisher(ViewGamePublisher viewGamePublisher);

    ViewGamePublisher SignedUnsignedUpdateViewGamePublisher(ViewGamePublisher viewGamePublisher);

    ViewGamePublisher ApproveCompeteRejectRevokeViewGamePublisher(ViewGamePublisher viewGamePublisher, string noteMessage);

    ViewGamePublisher DeleteViewGamePublisher(int gamePublisherId,ViewGamePublisher viewGamePublisher);

    #endregion
    }
  

    }
  