
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("GamePublisherXml")]
    public partial class GamePublisherXml
    {

    #region GamePublishersXml

    [XmlArray("GamePublisherLists")]
    [XmlArrayItem("GamePublisher")]
    public List<GamePublisher> GamePublisherLists;

    public GamePublisherXml()
    {
    GamePublisherLists = new List<GamePublisher>();
    }
    #endregion
    }
    }
  