
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    public partial class RegionSales : BaseObject
    {
    #region Properties
    private int _regionSalesId;
/// <summary>
///RegionSalesId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Region Sales Id")]

public int RegionSalesId {
get {return _regionSalesId;}
set{ _regionSalesId = value;}
}

private int _region_id;
/// <summary>
///Region_id
/// </summary>
[Required(ErrorMessage = "This Region id is required.")]
[DisplayName("Region id")]
[Range(1, int.MaxValue, ErrorMessage="Region id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Region_id {
get {return _region_id;}
set{ _region_id = value;}
}

private int _game_platform_id;
/// <summary>
///Game_platform_id
/// </summary>
[Required(ErrorMessage = "This Game platform id is required.")]
[DisplayName("Game platform id")]
[Range(1, int.MaxValue, ErrorMessage="Game platform id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Game_platform_id {
get {return _game_platform_id;}
set{ _game_platform_id = value;}
}

private decimal _num_sales;
/// <summary>
///Num_sales
/// </summary>
[Required(ErrorMessage = "This Num sales is required.")]
[DisplayName("Num sales")]
[Range(.01, double.MaxValue, ErrorMessage="Num sales cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:f}")]
public decimal Num_sales {
get {return _num_sales;}
set{ _num_sales = value;}
}

private bool _regionSalesActiveYesNo;
/// <summary>
///RegionSalesActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Region Sales Active Yes No is required.")]
[DisplayName("Region Sales Active Yes No")]

public bool RegionSalesActiveYesNo {
get {return _regionSalesActiveYesNo;}
set{ _regionSalesActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public RegionSales():base()
    {
    _regionSalesId = 0;
_region_id = 0;
_game_platform_id = 0;
_num_sales = 0.0M;
_regionSalesActiveYesNo = false;

    }
    #endregion

    }
    }
  