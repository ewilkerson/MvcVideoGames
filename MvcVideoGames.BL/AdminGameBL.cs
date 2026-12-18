
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminGameBL:IGameBL
    {

    #region AdminGameBL

    private readonly IGameRepository _context;

    public AdminGameBL(IGameRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Game>
    GetGames()
    {
    return this._context.GetGames();
    }

    public Game GetGameById(int gameId)
    {
    return this._context.GetGameById(gameId);
    }

    public bool InsertGame(Game game)
    {

    Dictionary<string, string> isVal = GameIsValid(game);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertGame(game);
    }
    return val;
    }

    public bool UpdateGame(Game game)
    {
    Dictionary<string, string> isVal = GameIsValid(game);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateGame(game);
    }
    return val;
    }

    public bool DeleteGame(int gameId, Game game)
    {

    bool val = gameId != 0;

    if(val)
    {
    this._context.DeleteGame(gameId, game);
    }
    return val;
    }

    public Dictionary<string,string>GameIsValid(Game game)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (game != null){
    
    if (game.GameId == 0)
    {
    isVal.Add("GameId", "Game Id cannot be zero.");
    }
  

    if (game.Genre_id == 0)
    {
    isVal.Add("Genre_id", "Genre id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(game.Game_name))
    {
    isVal.Add("Game_name", "Game name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("game", "game cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  