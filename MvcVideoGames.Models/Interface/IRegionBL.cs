
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IRegionBL
    {

    #region IRegionBL

    IEnumerable<Region>GetRegions();

    Region GetRegionById(int regionId);

    bool InsertRegion(Region region);

    bool UpdateRegion(Region region);

    bool DeleteRegion(int regionId,Region region);

    Dictionary<string,string> RegionIsValid(Region region);

    #endregion
    }
  

    }
  