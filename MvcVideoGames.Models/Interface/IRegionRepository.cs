
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IRegionRepository
    {

    #region IRegionRepository

    IEnumerable<Region>GetRegions();

    Region GetRegionById(int regionId);

    Region InsertRegion(Region region);

    Region UpdateRegion(Region region);

    Region DeleteRegion(int regionId,Region region);

    #endregion
    }
  

    }
  