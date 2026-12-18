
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

    
    public partial class AdminGamePlatformXmlRepository : SerializeDeserializeXmlRepository, IGamePlatformRepository
    {

    #region AdminGamePlatformXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlGamePlatform;

    public AdminGamePlatformXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlGamePlatform = xmlFolder + "\\GamePlatformXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlGamePlatform))
    {
    File.WriteAllText(xmlGamePlatform, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GamePlatformXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GamePlatformLists></GamePlatformLists></GamePlatformXml>");
    }


    }

    public IEnumerable<GamePlatform> GetGamePlatforms()
    {
    List<GamePlatform> gamePlatformLists = new List<GamePlatform>();

    try
    {
    GamePlatformXml gamePlatformXml = XmlDeserialize<GamePlatformXml>(xmlGamePlatform);
    gamePlatformLists = gamePlatformXml.GamePlatformLists;
    gamePlatformLists.Sort((u1, u2) => u1.GamePlatformId.CompareTo(u2.GamePlatformId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePlatformLists;
    }

    public GamePlatform GetGamePlatformById(int gamePlatformId)
    {
    GamePlatform gamePlatform = new GamePlatform();

    try
    {

    if(gamePlatformId != 0)
    {

    List<GamePlatform> gamePlatformLists = new List<GamePlatform>();

    GamePlatformXml gamePlatformXml = XmlDeserialize<GamePlatformXml>(xmlGamePlatform);
    gamePlatformLists = gamePlatformXml.GamePlatformLists.Where(a => a.GamePlatformId == gamePlatformId).ToList();
    gamePlatformLists.Sort((u1, u2) => u1.GamePlatformId.CompareTo(u2.GamePlatformId));
    gamePlatform = gamePlatformLists.FirstOrDefault();

    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "gamePlatformId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePlatform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePlatform;
    }

    public GamePlatform InsertGamePlatform(GamePlatform gamePlatform)
    {

    try
    {
    if(gamePlatform != null)
    {
    if(gamePlatform.GamePlatformId != 0)
    {

    GamePlatformXml gamePlatformXml = XmlDeserialize<GamePlatformXml>(xmlGamePlatform);

    if (gamePlatformXml.GamePlatformLists == null)
    {
    gamePlatformXml.GamePlatformLists = new List<GamePlatform>();
    }

    gamePlatformXml.GamePlatformLists.Sort((u1, u2) => u1.GamePlatformId.CompareTo(u2.GamePlatformId));
    gamePlatform.GamePlatformId = gamePlatformXml.GamePlatformLists.Count == 0 ? 1 : gamePlatformXml.GamePlatformLists.Max(x => x.GamePlatformId) + 1;
    gamePlatformXml.GamePlatformLists.Add(gamePlatform);
    XmlSerialize(gamePlatformXml, xmlGamePlatform);

    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "GamePlatformId cannot be zero.";
    }

    }
    else
    {
    gamePlatform = new GamePlatform(){
    ErrID = 1,
    ErrText = "GamePlatform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePlatform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePlatform;
    }

    public GamePlatform UpdateGamePlatform(GamePlatform gamePlatform)
    {

    try
    {
    if(gamePlatform != null)
    {
    if(gamePlatform.GamePlatformId != 0)
    {

    GamePlatformXml gamePlatformXml = XmlDeserialize<GamePlatformXml>(xmlGamePlatform);

    if (gamePlatformXml.GamePlatformLists == null)
    {
    gamePlatformXml.GamePlatformLists = new List<GamePlatform>();
    }

    foreach (GamePlatform _gamePlatform in gamePlatformXml.GamePlatformLists)
    {
    if (_gamePlatform.GamePlatformId == gamePlatform.GamePlatformId)
    {
    _gamePlatform.Game_publisher_id = gamePlatform.Game_publisher_id;
_gamePlatform.Platform_id = gamePlatform.Platform_id;
_gamePlatform.Release_year = gamePlatform.Release_year;
_gamePlatform.GamePlatformActiveYesNo = gamePlatform.GamePlatformActiveYesNo;

    _gamePlatform.UpdateUserName = gamePlatform.UpdateUserName;
    _gamePlatform.UpdateFullName = gamePlatform.UpdateFullName;
    _gamePlatform.UpdateDate = gamePlatform.UpdateDate;
    XmlSerialize(gamePlatformXml, xmlGamePlatform);
    break;
    }
    }

    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "GamePlatformId cannot be zero.";
    }

    }
    else
    {
    gamePlatform = new GamePlatform(){
    ErrID = 1,
    ErrText = "GamePlatform cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(gamePlatform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePlatform;
    }

    public GamePlatform DeleteGamePlatform(int gamePlatformId, GamePlatform gamePlatform)
    {

    try
    {

    if(gamePlatform != null)
    {
    if(gamePlatformId != 0)
    {

    GamePlatformXml gamePlatformXml = XmlDeserialize<GamePlatformXml>(xmlGamePlatform);

    if (gamePlatformXml.GamePlatformLists == null)
    {
    gamePlatformXml.GamePlatformLists = new List<GamePlatform>();
    }

    gamePlatformXml.GamePlatformLists.RemoveAll(x => x.GamePlatformId == gamePlatformId);
    XmlSerialize(gamePlatformXml, xmlGamePlatform);

    gamePlatform.DeleteTrueFalse = true;

    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "gamePlatformId cannot be zero.";
    }
    }
    else
    {
    gamePlatform = new GamePlatform(){
    ErrID = 1,
    ErrText = "GamePlatform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gamePlatform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gamePlatform;
    }

    private void XmlErrors(GamePlatform gamePlatform)
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  