
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("GameXml")]
    public partial class GameXml
    {

    #region GamesXml

    [XmlArray("GameLists")]
    [XmlArrayItem("Game")]
    public List<Game> GameLists;

    public GameXml()
    {
    GameLists = new List<Game>();
    }
    #endregion
    }
    }
  