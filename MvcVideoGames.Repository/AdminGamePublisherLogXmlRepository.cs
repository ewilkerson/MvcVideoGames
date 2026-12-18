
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

    
    public partial class AdminGamePublisherLogXmlRepository : SerializeDeserializeXmlRepository, IGamePublisherLogRepository
    {

    #region AdminGamePublisherLogXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlGamePublisherLog;

    public AdminGamePublisherLogXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlGamePublisherLog = xmlFolder + "\\GamePublisherLogXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlGamePublisherLog))
    {
    File.WriteAllText(xmlGamePublisherLog, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GamePublisherLogXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GamePublisherLogLists></GamePublisherLogLists></GamePublisherLogXml>");
    }


    }

    public IEnumerable<GamePublisherLog> GetGamePublisherLogs()
    {
    List<GamePublisherLog> gamePublisherLogLists = new List<GamePublisherLog>();

    try
    {
    GamePublisherLogXml gamePublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);
    gamePublisherLogLists = gamePublisherLogXml.GamePublisherLogLists;
    gamePublisherLogLists.Sort((u1, u2) => u1.GamePublisherLogID.CompareTo(u2.GamePublisherLogID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherLogLists;
    }

    public GamePublisherLog GetGamePublisherLogById(int gamePublisherLogID)
    {
    GamePublisherLog gamePublisherLog = new GamePublisherLog();

    try
    {

    if(gamePublisherLogID != 0)
    {

    List<GamePublisherLog> gamePublisherLogLists = new List<GamePublisherLog>();

    GamePublisherLogXml gamePublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);
    gamePublisherLogLists = gamePublisherLogXml.GamePublisherLogLists.Where(a => a.GamePublisherLogID == gamePublisherLogID).ToList();
    gamePublisherLogLists.Sort((u1, u2) => u1.GamePublisherLogID.CompareTo(u2.GamePublisherLogID));
    gamePublisherLog = gamePublisherLogLists.FirstOrDefault();

    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "gamePublisherLogID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherLog;
    }

    public GamePublisherLog InsertGamePublisherLog(GamePublisherLog gamePublisherLog)
    {

    try
    {
    if(gamePublisherLog != null)
    {
    if(gamePublisherLog.GamePublisherLogID != 0)
    {

    GamePublisherLogXml gamePublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);

    if (gamePublisherLogXml.GamePublisherLogLists == null)
    {
    gamePublisherLogXml.GamePublisherLogLists = new List<GamePublisherLog>();
    }

    gamePublisherLogXml.GamePublisherLogLists.Sort((u1, u2) => u1.GamePublisherLogID.CompareTo(u2.GamePublisherLogID));
    gamePublisherLog.GamePublisherLogID = gamePublisherLogXml.GamePublisherLogLists.Count == 0 ? 1 : gamePublisherLogXml.GamePublisherLogLists.Max(x => x.GamePublisherLogID) + 1;
    gamePublisherLogXml.GamePublisherLogLists.Add(gamePublisherLog);
    XmlSerialize(gamePublisherLogXml, xmlGamePublisherLog);

    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "GamePublisherLogID cannot be zero.";
    }

    }
    else
    {
    gamePublisherLog = new GamePublisherLog(){
    ErrID = 1,
    ErrText = "GamePublisherLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherLog;
    }

    public GamePublisherLog UpdateGamePublisherLog(GamePublisherLog gamePublisherLog)
    {

    try
    {
    if(gamePublisherLog != null)
    {
    if(gamePublisherLog.GamePublisherLogID != 0)
    {

    GamePublisherLogXml gamePublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);

    if (gamePublisherLogXml.GamePublisherLogLists == null)
    {
    gamePublisherLogXml.GamePublisherLogLists = new List<GamePublisherLog>();
    }

    foreach (GamePublisherLog _gamePublisherLog in gamePublisherLogXml.GamePublisherLogLists)
    {
    if (_gamePublisherLog.GamePublisherLogID == gamePublisherLog.GamePublisherLogID)
    {
    _gamePublisherLog.GamePublisherId = gamePublisherLog.GamePublisherId;
_gamePublisherLog.LogMessage = gamePublisherLog.LogMessage;

    _gamePublisherLog.UpdateUserName = gamePublisherLog.UpdateUserName;
    _gamePublisherLog.UpdateFullName = gamePublisherLog.UpdateFullName;
    _gamePublisherLog.UpdateDate = gamePublisherLog.UpdateDate;
    XmlSerialize(gamePublisherLogXml, xmlGamePublisherLog);
    break;
    }
    }

    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "GamePublisherLogID cannot be zero.";
    }

    }
    else
    {
    gamePublisherLog = new GamePublisherLog(){
    ErrID = 1,
    ErrText = "GamePublisherLog cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherLog;
    }

    public GamePublisherLog DeleteGamePublisherLog(int gamePublisherLogID, GamePublisherLog gamePublisherLog)
    {

    try
    {

    if(gamePublisherLog != null)
    {
    if(gamePublisherLogID != 0)
    {

    GamePublisherLogXml gamePublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);

    if (gamePublisherLogXml.GamePublisherLogLists == null)
    {
    gamePublisherLogXml.GamePublisherLogLists = new List<GamePublisherLog>();
    }

    gamePublisherLogXml.GamePublisherLogLists.RemoveAll(x => x.GamePublisherLogID == gamePublisherLogID);
    XmlSerialize(gamePublisherLogXml, xmlGamePublisherLog);

    gamePublisherLog.DeleteTrueFalse = true;

    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "gamePublisherLogID cannot be zero.";
    }
    }
    else
    {
    gamePublisherLog = new GamePublisherLog(){
    ErrID = 1,
    ErrText = "GamePublisherLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePublisherLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePublisherLog;
    }

    private void XmlErrors(GamePublisherLog gamePublisherLog)
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  