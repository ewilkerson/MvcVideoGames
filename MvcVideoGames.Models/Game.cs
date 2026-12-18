
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    public partial class Game : BaseObject
    {
    #region Properties
    private int _gameId;
/// <summary>
///GameId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Game Id")]

public int GameId {
get {return _gameId;}
set{ _gameId = value;}
}

private int _genre_id;
/// <summary>
///Genre_id
/// </summary>
[Required(ErrorMessage = "This Genre id is required.")]
[DisplayName("Genre id")]
[Range(1, int.MaxValue, ErrorMessage="Genre id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Genre_id {
get {return _genre_id;}
set{ _genre_id = value;}
}

private string _game_name;
/// <summary>
///Game_name
/// </summary>
[Required(ErrorMessage = "This Game name is required.")]
[DisplayName("Game name")]
[DataType(DataType.MultilineText)]
[StringLength(200, MinimumLength = 1, ErrorMessage="Game name cannot be null or empty or only have white space or 200 characters maximum.")]
public string Game_name {
get {return _game_name;}
set{ _game_name = value;}
}

private bool _gameActiveYesNo;
/// <summary>
///GameActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Game Active Yes No is required.")]
[DisplayName("Game Active Yes No")]

public bool GameActiveYesNo {
get {return _gameActiveYesNo;}
set{ _gameActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public Game():base()
    {
    _gameId = 0;
_genre_id = 0;
_game_name = string.Empty;
_gameActiveYesNo = false;

    }
    #endregion

    }
    }
  