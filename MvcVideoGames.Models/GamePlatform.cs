
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    public partial class GamePlatform : BaseObject
    {
    #region Properties
    private int _gamePlatformId;
/// <summary>
///GamePlatformId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Game Platform Id")]

public int GamePlatformId {
get {return _gamePlatformId;}
set{ _gamePlatformId = value;}
}

private int _game_publisher_id;
/// <summary>
///Game_publisher_id
/// </summary>
[Required(ErrorMessage = "This Game publisher id is required.")]
[DisplayName("Game publisher id")]
[Range(1, int.MaxValue, ErrorMessage="Game publisher id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Game_publisher_id {
get {return _game_publisher_id;}
set{ _game_publisher_id = value;}
}

private int _platform_id;
/// <summary>
///Platform_id
/// </summary>
[Required(ErrorMessage = "This Platform id is required.")]
[DisplayName("Platform id")]
[Range(1, int.MaxValue, ErrorMessage="Platform id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Platform_id {
get {return _platform_id;}
set{ _platform_id = value;}
}

private int _release_year;
/// <summary>
///Release_year
/// </summary>
[Required(ErrorMessage = "This Release year is required.")]
[DisplayName("Release year")]
[Range(1, int.MaxValue, ErrorMessage="Release year cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Release_year {
get {return _release_year;}
set{ _release_year = value;}
}

private bool _gamePlatformActiveYesNo;
/// <summary>
///GamePlatformActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Game Platform Active Yes No is required.")]
[DisplayName("Game Platform Active Yes No")]

public bool GamePlatformActiveYesNo {
get {return _gamePlatformActiveYesNo;}
set{ _gamePlatformActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public GamePlatform():base()
    {
    _gamePlatformId = 0;
_game_publisher_id = 0;
_platform_id = 0;
_release_year = 0;
_gamePlatformActiveYesNo = false;

    }
    #endregion

    }
    }
  