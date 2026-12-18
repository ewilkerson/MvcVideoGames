
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    public partial class Publisher : BaseObject
    {
    #region Properties
    private int _publisherId;
/// <summary>
///PublisherId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Publisher Id")]

public int PublisherId {
get {return _publisherId;}
set{ _publisherId = value;}
}

private string _publisher_name;
/// <summary>
///Publisher_name
/// </summary>
[Required(ErrorMessage = "This Publisher name is required.")]
[DisplayName("Publisher name")]
[DataType(DataType.MultilineText)]
[StringLength(100, MinimumLength = 1, ErrorMessage="Publisher name cannot be null or empty or only have white space or 100 characters maximum.")]
public string Publisher_name {
get {return _publisher_name;}
set{ _publisher_name = value;}
}

private bool _publisherActiveYesNo;
/// <summary>
///PublisherActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Publisher Active Yes No is required.")]
[DisplayName("Publisher Active Yes No")]

public bool PublisherActiveYesNo {
get {return _publisherActiveYesNo;}
set{ _publisherActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public Publisher():base()
    {
    _publisherId = 0;
_publisher_name = string.Empty;
_publisherActiveYesNo = false;

    }
    #endregion

    }
    }
  