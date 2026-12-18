
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("GamePlatformXml")]
    public partial class GamePlatformXml
    {

    #region GamePlatformsXml

    [XmlArray("GamePlatformLists")]
    [XmlArrayItem("GamePlatform")]
    public List<GamePlatform> GamePlatformLists;

    public GamePlatformXml()
    {
    GamePlatformLists = new List<GamePlatform>();
    }
    #endregion
    }
    }
  