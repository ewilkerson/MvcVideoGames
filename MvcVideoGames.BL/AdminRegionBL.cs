
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminRegionBL:IRegionBL
    {

    #region AdminRegionBL

    private readonly IRegionRepository _context;

    public AdminRegionBL(IRegionRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Region>
    GetRegions()
    {
    return this._context.GetRegions();
    }

    public Region GetRegionById(int regionId)
    {
    return this._context.GetRegionById(regionId);
    }

    public bool InsertRegion(Region region)
    {

    Dictionary<string, string> isVal = RegionIsValid(region);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertRegion(region);
    }
    return val;
    }

    public bool UpdateRegion(Region region)
    {
    Dictionary<string, string> isVal = RegionIsValid(region);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateRegion(region);
    }
    return val;
    }

    public bool DeleteRegion(int regionId, Region region)
    {

    bool val = regionId != 0;

    if(val)
    {
    this._context.DeleteRegion(regionId, region);
    }
    return val;
    }

    public Dictionary<string,string>RegionIsValid(Region region)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (region != null){
    
    if (region.RegionId == 0)
    {
    isVal.Add("RegionId", "Region Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(region.Region_name))
    {
    isVal.Add("Region_name", "Region name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("region", "region cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  