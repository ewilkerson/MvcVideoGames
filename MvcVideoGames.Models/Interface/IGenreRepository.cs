
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IGenreRepository
    {

    #region IGenreRepository

    IEnumerable<Genre>GetGenres();

    Genre GetGenreById(int genreId);

    Genre InsertGenre(Genre genre);

    Genre UpdateGenre(Genre genre);

    Genre DeleteGenre(int genreId,Genre genre);

    #endregion
    }
  

    }
  