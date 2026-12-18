
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Areas.Admin.Models
    {
    public partial class GamePublisherApproveViewModel
    {
    #region Properties
    private int _gamePublisherApproveID;
/// <summary>
///GamePublisherApproveID
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Game Publisher Approve ID")]

public int GamePublisherApproveID {
get {return _gamePublisherApproveID;}
set{ _gamePublisherApproveID = value;}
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

private int _userInfoID;
/// <summary>
///UserInfoID
/// </summary>
[Required(ErrorMessage = "This User Info ID is required.")]
[DisplayName("User Info ID")]
[Range(1, int.MaxValue, ErrorMessage="User Info ID cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int UserInfoID {
get {return _userInfoID;}
set{ _userInfoID = value;}
}

private string _userInfoJobTitle;
/// <summary>
///UserInfoJobTitle
/// </summary>
[Required(ErrorMessage = "This User Info Job Title is required.")]
[DisplayName("User Info Job Title")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="User Info Job Title cannot be null or empty or only have white space or 50 characters maximum.")]
public string UserInfoJobTitle {
get {return _userInfoJobTitle;}
set{ _userInfoJobTitle = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  