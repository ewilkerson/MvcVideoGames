
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    public partial class Genre : BaseObject
    {
    #region Properties
    private int _genreId;
/// <summary>
///GenreId
/// </summary>
[ScaffoldColumn(false)]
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


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public Genre():base()
    {
    _genreId = 0;
_genre_name = string.Empty;
_genreActiveYesNo = false;

    }
    #endregion

    }
    }
  