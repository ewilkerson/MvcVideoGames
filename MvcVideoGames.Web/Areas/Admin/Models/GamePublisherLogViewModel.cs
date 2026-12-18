
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Areas.Admin.Models
    {
    public partial class GamePublisherLogViewModel
    {
    #region Properties
    private int _gamePublisherLogID;
/// <summary>
///GamePublisherLogID
/// </summary>
[HiddenInput(DisplayValue = false)]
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



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  