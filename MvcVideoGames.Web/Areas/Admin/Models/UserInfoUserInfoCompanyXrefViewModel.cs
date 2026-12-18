
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Areas.Admin.Models
    {
    public partial class UserInfoUserInfoCompanyXrefViewModel
    {
    #region Properties
    private int _userInfoUserInfoCompanyXrefID;
/// <summary>
///UserInfoUserInfoCompanyXrefID
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("User Info User Info Company Xref ID")]

public int UserInfoUserInfoCompanyXrefID {
get {return _userInfoUserInfoCompanyXrefID;}
set{ _userInfoUserInfoCompanyXrefID = value;}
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

private int _userInfoCompanyID;
/// <summary>
///UserInfoCompanyID
/// </summary>
[Required(ErrorMessage = "This User Info Company ID is required.")]
[DisplayName("User Info Company ID")]
[Range(1, int.MaxValue, ErrorMessage="User Info Company ID cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int UserInfoCompanyID {
get {return _userInfoCompanyID;}
set{ _userInfoCompanyID = value;}
}

private bool _userInfoUserInfoCompanyXrefEmailAddressActiveYesNo;
/// <summary>
///UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo
/// </summary>
[Required(ErrorMessage = "This User Info User Info Company Xref Email Address Active Yes No is required.")]
[DisplayName("User Info User Info Company Xref Email Address Active Yes No")]

public bool UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo {
get {return _userInfoUserInfoCompanyXrefEmailAddressActiveYesNo;}
set{ _userInfoUserInfoCompanyXrefEmailAddressActiveYesNo = value;}
}

private bool _userInfoUserInfoCompanyXrefActiveYesNo;
/// <summary>
///UserInfoUserInfoCompanyXrefActiveYesNo
/// </summary>
[Required(ErrorMessage = "This User Info User Info Company Xref Active Yes No is required.")]
[DisplayName("User Info User Info Company Xref Active Yes No")]

public bool UserInfoUserInfoCompanyXrefActiveYesNo {
get {return _userInfoUserInfoCompanyXrefActiveYesNo;}
set{ _userInfoUserInfoCompanyXrefActiveYesNo = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  