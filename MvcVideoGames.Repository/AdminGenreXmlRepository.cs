
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Dapper;
    using System.IO;
    using System.Web;
    using System.Xml.Serialization;
    using System.Linq;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.Repository
    {

    
    public partial class AdminGenreXmlRepository : SerializeDeserializeXmlRepository, IGenreRepository
    {

    #region AdminGenreXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlGenre;

    public AdminGenreXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlGenre = xmlFolder + "\\GenreXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlGenre))
    {
    File.WriteAllText(xmlGenre, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GenreXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GenreLists></GenreLists></GenreXml>");
    }


    }

    public IEnumerable<Genre> GetGenres()
    {
    List<Genre> genreLists = new List<Genre>();

    try
    {
    GenreXml genreXml = XmlDeserialize<GenreXml>(xmlGenre);
    genreLists = genreXml.GenreLists;
    genreLists.Sort((u1, u2) => u1.GenreId.CompareTo(u2.GenreId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return genreLists;
    }

    public Genre GetGenreById(int genreId)
    {
    Genre genre = new Genre();

    try
    {

    if(genreId != 0)
    {

    List<Genre> genreLists = new List<Genre>();

    GenreXml genreXml = XmlDeserialize<GenreXml>(xmlGenre);
    genreLists = genreXml.GenreLists.Where(a => a.GenreId == genreId).ToList();
    genreLists.Sort((u1, u2) => u1.GenreId.CompareTo(u2.GenreId));
    genre = genreLists.FirstOrDefault();

    }
    else
    {
    genre.ErrID = 1;
    genre.ErrText = "genreId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(genre);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return genre;
    }

    public Genre InsertGenre(Genre genre)
    {

    try
    {
    if(genre != null)
    {
    if(genre.GenreId != 0)
    {

    GenreXml genreXml = XmlDeserialize<GenreXml>(xmlGenre);

    if (genreXml.GenreLists == null)
    {
    genreXml.GenreLists = new List<Genre>();
    }

    genreXml.GenreLists.Sort((u1, u2) => u1.GenreId.CompareTo(u2.GenreId));
    genre.GenreId = genreXml.GenreLists.Count == 0 ? 1 : genreXml.GenreLists.Max(x => x.GenreId) + 1;
    genreXml.GenreLists.Add(genre);
    XmlSerialize(genreXml, xmlGenre);

    }
    else
    {
    genre.ErrID = 1;
    genre.ErrText = "GenreId cannot be zero.";
    }

    }
    else
    {
    genre = new Genre(){
    ErrID = 1,
    ErrText = "Genre cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(genre);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return genre;
    }

    public Genre UpdateGenre(Genre genre)
    {

    try
    {
    if(genre != null)
    {
    if(genre.GenreId != 0)
    {

    GenreXml genreXml = XmlDeserialize<GenreXml>(xmlGenre);

    if (genreXml.GenreLists == null)
    {
    genreXml.GenreLists = new List<Genre>();
    }

    foreach (Genre _genre in genreXml.GenreLists)
    {
    if (_genre.GenreId == genre.GenreId)
    {
    _genre.Genre_name = genre.Genre_name;
_genre.GenreActiveYesNo = genre.GenreActiveYesNo;

    _genre.UpdateUserName = genre.UpdateUserName;
    _genre.UpdateFullName = genre.UpdateFullName;
    _genre.UpdateDate = genre.UpdateDate;
    XmlSerialize(genreXml, xmlGenre);
    break;
    }
    }

    }
    else
    {
    genre.ErrID = 1;
    genre.ErrText = "GenreId cannot be zero.";
    }

    }
    else
    {
    genre = new Genre(){
    ErrID = 1,
    ErrText = "Genre cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(genre);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return genre;
    }

    public Genre DeleteGenre(int genreId, Genre genre)
    {

    try
    {

    if(genre != null)
    {
    if(genreId != 0)
    {

    GenreXml genreXml = XmlDeserialize<GenreXml>(xmlGenre);

    if (genreXml.GenreLists == null)
    {
    genreXml.GenreLists = new List<Genre>();
    }

    genreXml.GenreLists.RemoveAll(x => x.GenreId == genreId);
    XmlSerialize(genreXml, xmlGenre);

    genre.DeleteTrueFalse = true;

    }
    else
    {
    genre.ErrID = 1;
    genre.ErrText = "genreId cannot be zero.";
    }
    }
    else
    {
    genre = new Genre(){
    ErrID = 1,
    ErrText = "Genre cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(genre);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return genre;
    }

    private void XmlErrors(Genre genre)
    {
    genre.ErrID = 1;
    genre.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  