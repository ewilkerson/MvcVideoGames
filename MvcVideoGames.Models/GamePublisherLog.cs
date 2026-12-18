
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    public partial class GamePublisherLog : BaseObject
    {
    #region Properties
    private int _gamePublisherLogID;
/// <summary>
///GamePublisherLogID
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Game Publisher Log ID")]

public int GamePublisherLogID {
get {return _gamePublisherLogID;}
set{ _gamePublisherLogID = value;}
}

private int _gamePublisherId;
/// <summary>
///GamePublisherId
/// </summary>
[Required(ErrorMessage = "This Game Publisher Id is required.")]
[DisplayName("Game Publisher Id")]
[Range(1, int.MaxValue, ErrorMessage="Game Publisher Id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int GamePublisherId {
get {return _gamePublisherId;}
set{ _gamePublisherId = value;}
}

private string _logMessage;
/// <summary>
///LogMessage
/// </summary>
[Required(ErrorMessage = "This Log Message is required.")]
[DisplayName("Log Message")]
[DataType(DataType.MultilineText)]
[StringLength(2000, MinimumLength = 1, ErrorMessage="Log Message cannot be null or empty or only have white space or 2000 characters maximum.")]
public string LogMessage {
get {return _logMessage;}
set{ _logMessage = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public GamePublisherLog():base()
    {
    _gamePublisherLogID = 0;
_gamePublisherId = 0;
_logMessage = string.Empty;

    }
    #endregion

    }
    }
  