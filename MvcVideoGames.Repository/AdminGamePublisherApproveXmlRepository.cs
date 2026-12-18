
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Dapper;
    using System.IO;
    using System.Web;
    using System.Xml.Serialization;
    using System.Linq;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.Repository
    {

    
    public partial class AdminGamePublisherApproveXmlRepository : SerializeDeserializeXmlRepository, IGamePublisherApproveRepository
    {

    #region AdminGamePublisherApproveXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlGamePublisherApprove;

    public AdminGamePublisherApproveXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlGamePublisherApprove = xmlFolder + "\\GamePublisherApproveXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlGamePublisherApprove))
    {
    File.WriteAllText(xmlGamePublisherApprove, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GamePublisherApproveXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GamePublisherApproveLists></GamePublisherApproveLists></GamePublisherApproveXml>");
    }


    }

    public IEnumerable<GamePublisherApprove> GetGamePublisherApproves()
    {
    List<GamePublisherApprove> gamePublisherApproveLists = new List<GamePublisherApprove>();

    try
    {
    GamePublisherApproveXml gamePublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);
    gamePublisherApproveLists = gamePublisherApproveXml.GamePublisherApproveLists;
    gamePublisherApproveLists.Sort((u1, u2) => u1.GamePublisherApproveID.CompareTo(u2.GamePublisherApproveID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherApproveLists;
    }

    public GamePublisherApprove GetGamePublisherApproveById(int gamePublisherApproveID)
    {
    GamePublisherApprove gamePublisherApprove = new GamePublisherApprove();

    try
    {

    if(gamePublisherApproveID != 0)
    {

    List<GamePublisherApprove> gamePublisherApproveLists = new List<GamePublisherApprove>();

    GamePublisherApproveXml gamePublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);
    gamePublisherApproveLists = gamePublisherApproveXml.GamePublisherApproveLists.Where(a => a.GamePublisherApproveID == gamePublisherApproveID).ToList();
    gamePublisherApproveLists.Sort((u1, u2) => u1.GamePublisherApproveID.CompareTo(u2.GamePublisherApproveID));
    gamePublisherApprove = gamePublisherApproveLists.FirstOrDefault();

    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "gamePublisherApproveID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherApprove;
    }

    public GamePublisherApprove InsertGamePublisherApprove(GamePublisherApprove gamePublisherApprove)
    {

    try
    {
    if(gamePublisherApprove != null)
    {
    if(gamePublisherApprove.GamePublisherApproveID != 0)
    {

    GamePublisherApproveXml gamePublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);

    if (gamePublisherApproveXml.GamePublisherApproveLists == null)
    {
    gamePublisherApproveXml.GamePublisherApproveLists = new List<GamePublisherApprove>();
    }

    gamePublisherApproveXml.GamePublisherApproveLists.Sort((u1, u2) => u1.GamePublisherApproveID.CompareTo(u2.GamePublisherApproveID));
    gamePublisherApprove.GamePublisherApproveID = gamePublisherApproveXml.GamePublisherApproveLists.Count == 0 ? 1 : gamePublisherApproveXml.GamePublisherApproveLists.Max(x => x.GamePublisherApproveID) + 1;
    gamePublisherApproveXml.GamePublisherApproveLists.Add(gamePublisherApprove);
    XmlSerialize(gamePublisherApproveXml, xmlGamePublisherApprove);

    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "GamePublisherApproveID cannot be zero.";
    }

    }
    else
    {
    gamePublisherApprove = new GamePublisherApprove(){
    ErrID = 1,
    ErrText = "GamePublisherApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherApprove;
    }

    public GamePublisherApprove UpdateGamePublisherApprove(GamePublisherApprove gamePublisherApprove)
    {

    try
    {
    if(gamePublisherApprove != null)
    {
    if(gamePublisherApprove.GamePublisherApproveID != 0)
    {

    GamePublisherApproveXml gamePublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);

    if (gamePublisherApproveXml.GamePublisherApproveLists == null)
    {
    gamePublisherApproveXml.GamePublisherApproveLists = new List<GamePublisherApprove>();
    }

    foreach (GamePublisherApprove _gamePublisherApprove in gamePublisherApproveXml.GamePublisherApproveLists)
    {
    if (_gamePublisherApprove.GamePublisherApproveID == gamePublisherApprove.GamePublisherApproveID)
    {
    _gamePublisherApprove.GamePublisherId = gamePublisherApprove.GamePublisherId;
_gamePublisherApprove.UserInfoID = gamePublisherApprove.UserInfoID;
_gamePublisherApprove.UserInfoJobTitle = gamePublisherApprove.UserInfoJobTitle;

    _gamePublisherApprove.UpdateUserName = gamePublisherApprove.UpdateUserName;
    _gamePublisherApprove.UpdateFullName = gamePublisherApprove.UpdateFullName;
    _gamePublisherApprove.UpdateDate = gamePublisherApprove.UpdateDate;
    XmlSerialize(gamePublisherApproveXml, xmlGamePublisherApprove);
    break;
    }
    }

    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "GamePublisherApproveID cannot be zero.";
    }

    }
    else
    {
    gamePublisherApprove = new GamePublisherApprove(){
    ErrID = 1,
    ErrText = "GamePublisherApprove cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherApprove;
    }

    public GamePublisherApprove DeleteGamePublisherApprove(int gamePublisherApproveID, GamePublisherApprove gamePublisherApprove)
    {

    try
    {

    if(gamePublisherApprove != null)
    {
    if(gamePublisherApproveID != 0)
    {

    GamePublisherApproveXml gamePublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);

    if (gamePublisherApproveXml.GamePublisherApproveLists == null)
    {
    gamePublisherApproveXml.GamePublisherApproveLists = new List<GamePublisherApprove>();
    }

    gamePublisherApproveXml.GamePublisherApproveLists.RemoveAll(x => x.GamePublisherApproveID == gamePublisherApproveID);
    XmlSerialize(gamePublisherApproveXml, xmlGamePublisherApprove);

    gamePublisherApprove.DeleteTrueFalse = true;

    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "gamePublisherApproveID cannot be zero.";
    }
    }
    else
    {
    gamePublisherApprove = new GamePublisherApprove(){
    ErrID = 1,
    ErrText = "GamePublisherApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherApprove;
    }

    private void XmlErrors(GamePublisherApprove gamePublisherApprove)
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  