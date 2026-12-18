
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("GamePublisherLogXml")]
    public partial class GamePublisherLogXml
    {

    #region GamePublisherLogsXml

    [XmlArray("GamePublisherLogLists")]
    [XmlArrayItem("GamePublisherLog")]
    public List<GamePublisherLog> GamePublisherLogLists;

    public GamePublisherLogXml()
    {
    GamePublisherLogLists = new List<GamePublisherLog>();
    }
    #endregion
    }
    }
  