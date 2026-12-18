
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminGenreBL:IGenreBL
    {

    #region AdminGenreBL

    private readonly IGenreRepository _context;

    public AdminGenreBL(IGenreRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Genre>
    GetGenres()
    {
    return this._context.GetGenres();
    }

    public Genre GetGenreById(int genreId)
    {
    return this._context.GetGenreById(genreId);
    }

    public bool InsertGenre(Genre genre)
    {

    Dictionary<string, string> isVal = GenreIsValid(genre);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertGenre(genre);
    }
    return val;
    }

    public bool UpdateGenre(Genre genre)
    {
    Dictionary<string, string> isVal = GenreIsValid(genre);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateGenre(genre);
    }
    return val;
    }

    public bool DeleteGenre(int genreId, Genre genre)
    {

    bool val = genreId != 0;

    if(val)
    {
    this._context.DeleteGenre(genreId, genre);
    }
    return val;
    }

    public Dictionary<string,string>GenreIsValid(Genre genre)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (genre != null){
    
    if (genre.GenreId == 0)
    {
    isVal.Add("GenreId", "Genre Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(genre.Genre_name))
    {
    isVal.Add("Genre_name", "Genre name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("genre", "genre cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  