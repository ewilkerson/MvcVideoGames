
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    public partial class Region : BaseObject
    {
    #region Properties
    private int _regionId;
/// <summary>
///RegionId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Region Id")]

public int RegionId {
get {return _regionId;}
set{ _regionId = value;}
}

private string _region_name;
/// <summary>
///Region_name
/// </summary>
[Required(ErrorMessage = "This Region name is required.")]
[DisplayName("Region name")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Region name cannot be null or empty or only have white space or 50 characters maximum.")]
public string Region_name {
get {return _region_name;}
set{ _region_name = value;}
}

private bool _regionActiveYesNo;
/// <summary>
///RegionActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Region Active Yes No is required.")]
[DisplayName("Region Active Yes No")]

public bool RegionActiveYesNo {
get {return _regionActiveYesNo;}
set{ _regionActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public Region():base()
    {
    _regionId = 0;
_region_name = string.Empty;
_regionActiveYesNo = false;

    }
    #endregion

    }
    }
  