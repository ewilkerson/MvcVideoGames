
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminRegionSalesBL:IRegionSalesBL
    {

    #region AdminRegionSalesBL

    private readonly IRegionSalesRepository _context;

    public AdminRegionSalesBL(IRegionSalesRepository context)
    {
    this._context = context;
    }

    public IEnumerable<RegionSales>
    GetRegionSaless()
    {
    return this._context.GetRegionSaless();
    }

    public RegionSales GetRegionSalesById(int regionSalesId)
    {
    return this._context.GetRegionSalesById(regionSalesId);
    }

    public bool InsertRegionSales(RegionSales regionSales)
    {

    Dictionary<string, string> isVal = RegionSalesIsValid(regionSales);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertRegionSales(regionSales);
    }
    return val;
    }

    public bool UpdateRegionSales(RegionSales regionSales)
    {
    Dictionary<string, string> isVal = RegionSalesIsValid(regionSales);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateRegionSales(regionSales);
    }
    return val;
    }

    public bool DeleteRegionSales(int regionSalesId, RegionSales regionSales)
    {

    bool val = regionSalesId != 0;

    if(val)
    {
    this._context.DeleteRegionSales(regionSalesId, regionSales);
    }
    return val;
    }

    public Dictionary<string,string>RegionSalesIsValid(RegionSales regionSales)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (regionSales != null){
    
    if (regionSales.RegionSalesId == 0)
    {
    isVal.Add("RegionSalesId", "Region Sales Id cannot be zero.");
    }
  

    if (regionSales.Region_id == 0)
    {
    isVal.Add("Region_id", "Region id cannot be zero.");
    }
  

    if (regionSales.Game_platform_id == 0)
    {
    isVal.Add("Game_platform_id", "Game platform id cannot be zero.");
    }
  

    if (regionSales.Num_sales == 0)
    {
    isVal.Add("Num_sales", "Num sales cannot be zero.");
    }
  


    } else
    {
    isVal.Add("regionSales", "regionSales cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  