
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcVideoGames.Models
    {
    [XmlRoot("GenreXml")]
    public partial class GenreXml
    {

    #region GenresXml

    [XmlArray("GenreLists")]
    [XmlArrayItem("Genre")]
    public List<Genre> GenreLists;

    public GenreXml()
    {
    GenreLists = new List<Genre>();
    }
    #endregion
    }
    }
  