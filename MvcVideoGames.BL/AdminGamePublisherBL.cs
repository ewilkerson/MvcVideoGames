
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminGamePublisherBL:IGamePublisherBL
    {

    #region AdminGamePublisherBL

    private readonly IGamePublisherRepository _context;

    public AdminGamePublisherBL(IGamePublisherRepository context)
    {
    this._context = context;
    }

    public IEnumerable<GamePublisher>
    GetGamePublishers()
    {
    return this._context.GetGamePublishers();
    }

    public GamePublisher GetGamePublisherById(int gamePublisherId)
    {
    return this._context.GetGamePublisherById(gamePublisherId);
    }

    public bool InsertGamePublisher(GamePublisher gamePublisher)
    {

    Dictionary<string, string> isVal = GamePublisherIsValid(gamePublisher);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertGamePublisher(gamePublisher);
    }
    return val;
    }

    public bool UpdateGamePublisher(GamePublisher gamePublisher)
    {
    Dictionary<string, string> isVal = GamePublisherIsValid(gamePublisher);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateGamePublisher(gamePublisher);
    }
    return val;
    }

    public bool DeleteGamePublisher(int gamePublisherId, GamePublisher gamePublisher)
    {

    bool val = gamePublisherId != 0;

    if(val)
    {
    this._context.DeleteGamePublisher(gamePublisherId, gamePublisher);
    }
    return val;
    }

    public Dictionary<string,string>GamePublisherIsValid(GamePublisher gamePublisher)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (gamePublisher != null){
    
    if (gamePublisher.GamePublisherId == 0)
    {
    isVal.Add("GamePublisherId", "Game Publisher Id cannot be zero.");
    }
  

    if (gamePublisher.GamePublisherUserInfoStatusID == 0)
    {
    isVal.Add("GamePublisherUserInfoStatusID", "Game Publisher User Info Status ID cannot be zero.");
    }
  

    if (gamePublisher.GamePublisherUserInfoCompanyID == 0)
    {
    isVal.Add("GamePublisherUserInfoCompanyID", "Game Publisher User Info Company ID cannot be zero.");
    }
  

    if (gamePublisher.GameId == 0)
    {
    isVal.Add("GameId", "Game Id cannot be zero.");
    }
  

    if (gamePublisher.PublisherId == 0)
    {
    isVal.Add("PublisherId", "Publisher Id cannot be zero.");
    }
  


    } else
    {
    isVal.Add("gamePublisher", "gamePublisher cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  