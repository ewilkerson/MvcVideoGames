
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("RegionSalesXml")]
    public partial class RegionSalesXml
    {

    #region RegionSalessXml

    [XmlArray("RegionSalesLists")]
    [XmlArrayItem("RegionSales")]
    public List<RegionSales> RegionSalesLists;

    public RegionSalesXml()
    {
    RegionSalesLists = new List<RegionSales>();
    }
    #endregion
    }
    }
  