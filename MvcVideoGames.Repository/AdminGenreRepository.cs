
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

    
    public partial class AdminGenreRepository : IGenreRepository
    {

    #region AdminGenreRepository

    public IEnumerable<Genre> GetGenres()
    {
    List <Genre> genreLists = new List<Genre>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGenres]"))
    {

    while (reader.Read())
    {
    Genre genre = new Genre();
    			if(reader["GenreId"] != DBNull.Value)
				genre.GenreId = int.Parse(reader["GenreId"].ToString());
			genre.Genre_name = reader["Genre_name"].ToString();
			if(reader["GenreActiveYesNo"] != DBNull.Value)
				genre.GenreActiveYesNo = bool.Parse(reader["GenreActiveYesNo"].ToString());

    genreLists.Add(genre);
    }
    }
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return genreLists;

    }

    public Genre GetGenreById(int genreId)
    {

    Genre genre = new Genre();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (genreId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenreId", genreId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGenreById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["GenreId"] != DBNull.Value)
				genre.GenreId = int.Parse(reader["GenreId"].ToString());
			genre.Genre_name = reader["Genre_name"].ToString();
			if(reader["GenreActiveYesNo"] != DBNull.Value)
				genre.GenreActiveYesNo = bool.Parse(reader["GenreActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    genre.ErrID = 1;
    genre.ErrText = "genreId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(genre);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return genre;

    }

    public Genre InsertGenre(Genre genre)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(genre != null)
    {
    if(genre.GenreId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenreId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Genre_name", genre.Genre_name);
parameters.Add(name:"@GenreActiveYesNo", genre.GenreActiveYesNo);

    parameters.Add(name: "@UpdateUserName", genre.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",genre.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertGenreById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    genre.ErrID = errID;
    genre.ErrText = errText;

    }
    else
    {
    			int genreId = parameters.Get<int>("@GenreId");
genre.GenreId = genreId;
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
    Errors(genre);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return genre;
    }

    public Genre UpdateGenre(Genre genre)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(genre != null)
    {

    if(genre.GenreId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenreId", genre.GenreId);
parameters.Add(name:"@Genre_name", genre.Genre_name);
parameters.Add(name:"@GenreActiveYesNo", genre.GenreActiveYesNo);

    parameters.Add(name: "@UpdateUserName", genre.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",genre.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateGenreById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    genre.ErrID = errID;
    genre.ErrText = errText;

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
    Errors(genre);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return genre;
    }

    public Genre DeleteGenre(int genreId,Genre genre)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(genre != null)
    {

    if(genreId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenreId", genreId);

    parameters.Add(name: "@UpdateUserName", genre.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",genre.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteGenreById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    genre.ErrID = errID;
    genre.ErrText = errText;
    }
    else
    {
    genre.DeleteTrueFalse = true;
    }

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
    Errors(genre);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return genre;
    }

    private void Errors(Genre genre)
    {
    genre.ErrID = 1;
    genre.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  