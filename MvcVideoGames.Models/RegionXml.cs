
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("RegionXml")]
    public partial class RegionXml
    {

    #region RegionsXml

    [XmlArray("RegionLists")]
    [XmlArrayItem("Region")]
    public List<Region> RegionLists;

    public RegionXml()
    {
    RegionLists = new List<Region>();
    }
    #endregion
    }
    }
  