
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

    
    public partial class AdminGameXmlRepository : SerializeDeserializeXmlRepository, IGameRepository
    {

    #region AdminGameXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlGame;

    public AdminGameXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlGame = xmlFolder + "\\GameXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlGame))
    {
    File.WriteAllText(xmlGame, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GameXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GameLists></GameLists></GameXml>");
    }


    }

    public IEnumerable<Game> GetGames()
    {
    List<Game> gameLists = new List<Game>();

    try
    {
    GameXml gameXml = XmlDeserialize<GameXml>(xmlGame);
    gameLists = gameXml.GameLists;
    gameLists.Sort((u1, u2) => u1.GameId.CompareTo(u2.GameId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gameLists;
    }

    public Game GetGameById(int gameId)
    {
    Game game = new Game();

    try
    {

    if(gameId != 0)
    {

    List<Game> gameLists = new List<Game>();

    GameXml gameXml = XmlDeserialize<GameXml>(xmlGame);
    gameLists = gameXml.GameLists.Where(a => a.GameId == gameId).ToList();
    gameLists.Sort((u1, u2) => u1.GameId.CompareTo(u2.GameId));
    game = gameLists.FirstOrDefault();

    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "gameId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(game);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return game;
    }

    public Game InsertGame(Game game)
    {

    try
    {
    if(game != null)
    {
    if(game.GameId != 0)
    {

    GameXml gameXml = XmlDeserialize<GameXml>(xmlGame);

    if (gameXml.GameLists == null)
    {
    gameXml.GameLists = new List<Game>();
    }

    gameXml.GameLists.Sort((u1, u2) => u1.GameId.CompareTo(u2.GameId));
    game.GameId = gameXml.GameLists.Count == 0 ? 1 : gameXml.GameLists.Max(x => x.GameId) + 1;
    gameXml.GameLists.Add(game);
    XmlSerialize(gameXml, xmlGame);

    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "GameId cannot be zero.";
    }

    }
    else
    {
    game = new Game(){
    ErrID = 1,
    ErrText = "Game cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(game);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return game;
    }

    public Game UpdateGame(Game game)
    {

    try
    {
    if(game != null)
    {
    if(game.GameId != 0)
    {

    GameXml gameXml = XmlDeserialize<GameXml>(xmlGame);

    if (gameXml.GameLists == null)
    {
    gameXml.GameLists = new List<Game>();
    }

    foreach (Game _game in gameXml.GameLists)
    {
    if (_game.GameId == game.GameId)
    {
    _game.Genre_id = game.Genre_id;
_game.Game_name = game.Game_name;
_game.GameActiveYesNo = game.GameActiveYesNo;

    _game.UpdateUserName = game.UpdateUserName;
    _game.UpdateFullName = game.UpdateFullName;
    _game.UpdateDate = game.UpdateDate;
    XmlSerialize(gameXml, xmlGame);
    break;
    }
    }

    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "GameId cannot be zero.";
    }

    }
    else
    {
    game = new Game(){
    ErrID = 1,
    ErrText = "Game cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(game);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return game;
    }

    public Game DeleteGame(int gameId, Game game)
    {

    try
    {

    if(game != null)
    {
    if(gameId != 0)
    {

    GameXml gameXml = XmlDeserialize<GameXml>(xmlGame);

    if (gameXml.GameLists == null)
    {
    gameXml.GameLists = new List<Game>();
    }

    gameXml.GameLists.RemoveAll(x => x.GameId == gameId);
    XmlSerialize(gameXml, xmlGame);

    game.DeleteTrueFalse = true;

    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "gameId cannot be zero.";
    }
    }
    else
    {
    game = new Game(){
    ErrID = 1,
    ErrText = "Game cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(game);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return game;
    }

    private void XmlErrors(Game game)
    {
    game.ErrID = 1;
    game.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  