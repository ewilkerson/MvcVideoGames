
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IRegionSalesRepository
    {

    #region IRegionSalesRepository

    IEnumerable<RegionSales>GetRegionSaless();

    RegionSales GetRegionSalesById(int regionSalesId);

    RegionSales InsertRegionSales(RegionSales regionSales);

    RegionSales UpdateRegionSales(RegionSales regionSales);

    RegionSales DeleteRegionSales(int regionSalesId,RegionSales regionSales);

    #endregion
    }
  

    }
  