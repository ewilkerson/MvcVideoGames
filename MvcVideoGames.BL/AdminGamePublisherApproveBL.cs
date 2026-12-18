
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminGamePublisherApproveBL:IGamePublisherApproveBL
    {

    #region AdminGamePublisherApproveBL

    private readonly IGamePublisherApproveRepository _context;

    public AdminGamePublisherApproveBL(IGamePublisherApproveRepository context)
    {
    this._context = context;
    }

    public IEnumerable<GamePublisherApprove>
    GetGamePublisherApproves()
    {
    return this._context.GetGamePublisherApproves();
    }

    public GamePublisherApprove GetGamePublisherApproveById(int gamePublisherApproveID)
    {
    return this._context.GetGamePublisherApproveById(gamePublisherApproveID);
    }

    public bool InsertGamePublisherApprove(GamePublisherApprove gamePublisherApprove)
    {

    Dictionary<string, string> isVal = GamePublisherApproveIsValid(gamePublisherApprove);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertGamePublisherApprove(gamePublisherApprove);
    }
    return val;
    }

    public bool UpdateGamePublisherApprove(GamePublisherApprove gamePublisherApprove)
    {
    Dictionary<string, string> isVal = GamePublisherApproveIsValid(gamePublisherApprove);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateGamePublisherApprove(gamePublisherApprove);
    }
    return val;
    }

    public bool DeleteGamePublisherApprove(int gamePublisherApproveID, GamePublisherApprove gamePublisherApprove)
    {

    bool val = gamePublisherApproveID != 0;

    if(val)
    {
    this._context.DeleteGamePublisherApprove(gamePublisherApproveID, gamePublisherApprove);
    }
    return val;
    }

    public Dictionary<string,string>GamePublisherApproveIsValid(GamePublisherApprove gamePublisherApprove)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (gamePublisherApprove != null){
    
    if (gamePublisherApprove.GamePublisherApproveID == 0)
    {
    isVal.Add("GamePublisherApproveID", "Game Publisher Approve ID cannot be zero.");
    }
  

    if (gamePublisherApprove.GamePublisherId == 0)
    {
    isVal.Add("GamePublisherId", "Game Publisher Id cannot be zero.");
    }
  

    if (gamePublisherApprove.UserInfoID == 0)
    {
    isVal.Add("UserInfoID", "User Info ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(gamePublisherApprove.UserInfoJobTitle))
    {
    isVal.Add("UserInfoJobTitle", "User Info Job Title cannot be null or empty or only have white space.");
    }
  

    } else
    {
    isVal.Add("gamePublisherApprove", "gamePublisherApprove cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  