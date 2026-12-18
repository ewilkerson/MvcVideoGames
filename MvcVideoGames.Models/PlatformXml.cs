
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("PlatformXml")]
    public partial class PlatformXml
    {

    #region PlatformsXml

    [XmlArray("PlatformLists")]
    [XmlArrayItem("Platform")]
    public List<Platform> PlatformLists;

    public PlatformXml()
    {
    PlatformLists = new List<Platform>();
    }
    #endregion
    }
    }
  