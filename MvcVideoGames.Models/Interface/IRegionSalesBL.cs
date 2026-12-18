
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IRegionSalesBL
    {

    #region IRegionSalesBL

    IEnumerable<RegionSales>GetRegionSaless();

    RegionSales GetRegionSalesById(int regionSalesId);

    bool InsertRegionSales(RegionSales regionSales);

    bool UpdateRegionSales(RegionSales regionSales);

    bool DeleteRegionSales(int regionSalesId,RegionSales regionSales);

    Dictionary<string,string> RegionSalesIsValid(RegionSales regionSales);

    #endregion
    }
  

    }
  