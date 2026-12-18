
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IViewGamePublisherBL
    {

    #region IViewGamePublisherBL

    IEnumerable<ViewGamePublisher>GetViewGamePublishers(int userInfoID);

    IEnumerable<GamePublisherApprove> GetViewGamePublisherApprovesById(int gamePublisherId);

    IEnumerable<GamePublisherLog> GetViewGamePublisherLogsById(int gamePublisherId);

    IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID);

    ViewGamePublisher GetViewGamePublisherById(int gamePublisherId);

    bool InsertViewGamePublisher(ViewGamePublisher viewGamePublisher);

    bool UpdateViewGamePublisher(ViewGamePublisher viewGamePublisher);

    bool SignedUnsignedUpdateViewGamePublisher(ViewGamePublisher viewGamePublisher);

    bool ApproveCompeteRejectRevokeViewGamePublisher(ViewGamePublisher viewGamePublisher, string noteMessage);

    bool DeleteViewGamePublisher(int gamePublisherId,ViewGamePublisher viewGamePublisher);

    Dictionary<string,string> ViewGamePublisherIsValid(ViewGamePublisher viewGamePublisher);

    #endregion
    }
  

    }
  