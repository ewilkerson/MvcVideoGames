
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Areas.Admin.Models
    {
    public partial class PlatformViewModel
    {
    #region Properties
    private int _platformId;
/// <summary>
///PlatformId
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Platform Id")]

public int PlatformId {
get {return _platformId;}
set{ _platformId = value;}
}

private string _platform_name;
/// <summary>
///Platform_name
/// </summary>
[Required(ErrorMessage = "This Platform name is required.")]
[DisplayName("Platform name")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Platform name cannot be null or empty or only have white space or 50 characters maximum.")]
public string Platform_name {
get {return _platform_name;}
set{ _platform_name = value;}
}

private bool _platformActiveYesNo;
/// <summary>
///PlatformActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Platform Active Yes No is required.")]
[DisplayName("Platform Active Yes No")]

public bool PlatformActiveYesNo {
get {return _platformActiveYesNo;}
set{ _platformActiveYesNo = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  