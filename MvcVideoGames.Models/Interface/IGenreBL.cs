
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGenreBL
    {

    #region IGenreBL

    IEnumerable<Genre>GetGenres();

    Genre GetGenreById(int genreId);

    bool InsertGenre(Genre genre);

    bool UpdateGenre(Genre genre);

    bool DeleteGenre(int genreId,Genre genre);

    Dictionary<string,string> GenreIsValid(Genre genre);

    #endregion
    }
  

    }
  