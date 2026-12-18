
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Areas.Admin.Models
    {
    public partial class GenreViewModel
    {
    #region Properties
    private int _genreId;
/// <summary>
///GenreId
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Genre Id")]

public int GenreId {
get {return _genreId;}
set{ _genreId = value;}
}

private string _genre_name;
/// <summary>
///Genre_name
/// </summary>
[Required(ErrorMessage = "This Genre name is required.")]
[DisplayName("Genre name")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Genre name cannot be null or empty or only have white space or 50 characters maximum.")]
public string Genre_name {
get {return _genre_name;}
set{ _genre_name = value;}
}

private bool _genreActiveYesNo;
/// <summary>
///GenreActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Genre Active Yes No is required.")]
[DisplayName("Genre Active Yes No")]

public bool GenreActiveYesNo {
get {return _genreActiveYesNo;}
set{ _genreActiveYesNo = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  