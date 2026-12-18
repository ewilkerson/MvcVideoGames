
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("GamePublisherApproveXml")]
    public partial class GamePublisherApproveXml
    {

    #region GamePublisherApprovesXml

    [XmlArray("GamePublisherApproveLists")]
    [XmlArrayItem("GamePublisherApprove")]
    public List<GamePublisherApprove> GamePublisherApproveLists;

    public GamePublisherApproveXml()
    {
    GamePublisherApproveLists = new List<GamePublisherApprove>();
    }
    #endregion
    }
    }
  