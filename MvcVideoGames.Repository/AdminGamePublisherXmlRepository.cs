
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

    
    public partial class AdminGamePublisherXmlRepository : SerializeDeserializeXmlRepository, IGamePublisherRepository
    {

    #region AdminGamePublisherXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlGamePublisher;

    public AdminGamePublisherXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlGamePublisher = xmlFolder + "\\GamePublisherXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlGamePublisher))
    {
    File.WriteAllText(xmlGamePublisher, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GamePublisherXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GamePublisherLists></GamePublisherLists></GamePublisherXml>");
    }


    }

    public IEnumerable<GamePublisher> GetGamePublishers()
    {
    List<GamePublisher> gamePublisherLists = new List<GamePublisher>();

    try
    {
    GamePublisherXml gamePublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);
    gamePublisherLists = gamePublisherXml.GamePublisherLists;
    gamePublisherLists.Sort((u1, u2) => u1.GamePublisherId.CompareTo(u2.GamePublisherId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherLists;
    }

    public GamePublisher GetGamePublisherById(int gamePublisherId)
    {
    GamePublisher gamePublisher = new GamePublisher();

    try
    {

    if(gamePublisherId != 0)
    {

    List<GamePublisher> gamePublisherLists = new List<GamePublisher>();

    GamePublisherXml gamePublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);
    gamePublisherLists = gamePublisherXml.GamePublisherLists.Where(a => a.GamePublisherId == gamePublisherId).ToList();
    gamePublisherLists.Sort((u1, u2) => u1.GamePublisherId.CompareTo(u2.GamePublisherId));
    gamePublisher = gamePublisherLists.FirstOrDefault();

    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "gamePublisherId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisher;
    }

    public GamePublisher InsertGamePublisher(GamePublisher gamePublisher)
    {

    try
    {
    if(gamePublisher != null)
    {
    if(gamePublisher.GamePublisherId != 0)
    {

    GamePublisherXml gamePublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

    if (gamePublisherXml.GamePublisherLists == null)
    {
    gamePublisherXml.GamePublisherLists = new List<GamePublisher>();
    }

    gamePublisherXml.GamePublisherLists.Sort((u1, u2) => u1.GamePublisherId.CompareTo(u2.GamePublisherId));
    gamePublisher.GamePublisherId = gamePublisherXml.GamePublisherLists.Count == 0 ? 1 : gamePublisherXml.GamePublisherLists.Max(x => x.GamePublisherId) + 1;
    gamePublisherXml.GamePublisherLists.Add(gamePublisher);
    XmlSerialize(gamePublisherXml, xmlGamePublisher);

    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "GamePublisherId cannot be zero.";
    }

    }
    else
    {
    gamePublisher = new GamePublisher(){
    ErrID = 1,
    ErrText = "GamePublisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisher;
    }

    public GamePublisher UpdateGamePublisher(GamePublisher gamePublisher)
    {

    try
    {
    if(gamePublisher != null)
    {
    if(gamePublisher.GamePublisherId != 0)
    {

    GamePublisherXml gamePublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

    if (gamePublisherXml.GamePublisherLists == null)
    {
    gamePublisherXml.GamePublisherLists = new List<GamePublisher>();
    }

    foreach (GamePublisher _gamePublisher in gamePublisherXml.GamePublisherLists)
    {
    if (_gamePublisher.GamePublisherId == gamePublisher.GamePublisherId)
    {
    _gamePublisher.GamePublisherUserInfoStatusID = gamePublisher.GamePublisherUserInfoStatusID;
_gamePublisher.GamePublisherUserInfoCompanyID = gamePublisher.GamePublisherUserInfoCompanyID;
_gamePublisher.GameId = gamePublisher.GameId;
_gamePublisher.PublisherId = gamePublisher.PublisherId;
_gamePublisher.GamePublisherActiveYesNo = gamePublisher.GamePublisherActiveYesNo;

    _gamePublisher.UpdateUserName = gamePublisher.UpdateUserName;
    _gamePublisher.UpdateFullName = gamePublisher.UpdateFullName;
    _gamePublisher.UpdateDate = gamePublisher.UpdateDate;
    XmlSerialize(gamePublisherXml, xmlGamePublisher);
    break;
    }
    }

    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "GamePublisherId cannot be zero.";
    }

    }
    else
    {
    gamePublisher = new GamePublisher(){
    ErrID = 1,
    ErrText = "GamePublisher cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisher;
    }

    public GamePublisher DeleteGamePublisher(int gamePublisherId, GamePublisher gamePublisher)
    {

    try
    {

    if(gamePublisher != null)
    {
    if(gamePublisherId != 0)
    {

    GamePublisherXml gamePublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

    if (gamePublisherXml.GamePublisherLists == null)
    {
    gamePublisherXml.GamePublisherLists = new List<GamePublisher>();
    }

    gamePublisherXml.GamePublisherLists.RemoveAll(x => x.GamePublisherId == gamePublisherId);
    XmlSerialize(gamePublisherXml, xmlGamePublisher);

    gamePublisher.DeleteTrueFalse = true;

    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "gamePublisherId cannot be zero.";
    }
    }
    else
    {
    gamePublisher = new GamePublisher(){
    ErrID = 1,
    ErrText = "GamePublisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisher;
    }

    private void XmlErrors(GamePublisher gamePublisher)
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  