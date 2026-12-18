
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminViewGamePublisherBL:IViewGamePublisherBL
    {

    #region AdminViewGamePublisherBL

    private readonly IViewGamePublisherRepository _context;

    public AdminViewGamePublisherBL(IViewGamePublisherRepository context)
    {
    this._context = context;
    }

    public IEnumerable<ViewGamePublisher>
    GetViewGamePublishers(int userInfoID)
    {
    return this._context.GetViewGamePublishers(userInfoID);
    }

    public IEnumerable<GamePublisherApprove> GetViewGamePublisherApprovesById(int gamePublisherId)
    {
    return this._context.GetViewGamePublisherApprovesById(gamePublisherId);
    }

    public  IEnumerable<GamePublisherLog> GetViewGamePublisherLogsById(int gamePublisherId)
    {
    return this._context.GetViewGamePublisherLogsById(gamePublisherId);
    }

    public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
    {
    return this._context.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
    }

    public ViewGamePublisher GetViewGamePublisherById(int gamePublisherId)
    {
    return this._context.GetViewGamePublisherById(gamePublisherId);
    }

    public bool InsertViewGamePublisher(ViewGamePublisher viewGamePublisher)
    {

    bool val = true;
    if(val)
    {
    this._context.InsertViewGamePublisher(viewGamePublisher);
    }
    return val;
    }

    public bool UpdateViewGamePublisher(ViewGamePublisher viewGamePublisher)
    {

    bool val = true;
    if(val)
    {
    this._context.UpdateViewGamePublisher(viewGamePublisher);
    }
    return val;
    }

    public  bool SignedUnsignedUpdateViewGamePublisher(ViewGamePublisher viewGamePublisher)
    {
    Dictionary<string, string> isVal = ViewGamePublisherIsValid(viewGamePublisher);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.SignedUnsignedUpdateViewGamePublisher(viewGamePublisher);
    }
    return val;
    }

    public  bool ApproveCompeteRejectRevokeViewGamePublisher(ViewGamePublisher viewGamePublisher, string noteMessage)
    {
    Dictionary<string, string> isVal = ViewGamePublisherIsValid(viewGamePublisher);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.ApproveCompeteRejectRevokeViewGamePublisher(viewGamePublisher, noteMessage);
    }
    return val;
    }


    public bool DeleteViewGamePublisher(int gamePublisherId, ViewGamePublisher viewGamePublisher)
    {
    bool val = gamePublisherId != 0;

    if(val)
    {
    this._context.DeleteViewGamePublisher(gamePublisherId, viewGamePublisher);
    }
    return val;
    }

    public Dictionary<string,string>ViewGamePublisherIsValid(ViewGamePublisher viewGamePublisher)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (viewGamePublisher != null){
    
    if (viewGamePublisher.GamePublisherId == 0)
    {
    isVal.Add("GamePublisherId", "Game Publisher Id cannot be zero.");
    }
  

    if (viewGamePublisher.GamePublisherUserInfoStatusID == 0)
    {
    isVal.Add("GamePublisherUserInfoStatusID", "Game Publisher User Info Status ID cannot be zero.");
    }
  

    if (viewGamePublisher.GamePublisherUserInfoCompanyID == 0)
    {
    isVal.Add("GamePublisherUserInfoCompanyID", "Game Publisher User Info Company ID cannot be zero.");
    }
  

    if (viewGamePublisher.GameId == 0)
    {
    isVal.Add("GameId", "Game Id cannot be zero.");
    }
  

    if (viewGamePublisher.PublisherId == 0)
    {
    isVal.Add("PublisherId", "Publisher Id cannot be zero.");
    }
  


    } else
    {
    isVal.Add("viewGamePublisher", "viewGamePublisher cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  