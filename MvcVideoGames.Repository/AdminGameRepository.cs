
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

    
    public partial class AdminGameRepository : IGameRepository
    {

    #region AdminGameRepository

    public IEnumerable<Game> GetGames()
    {
    List <Game> gameLists = new List<Game>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGames]"))
    {

    while (reader.Read())
    {
    Game game = new Game();
    			if(reader["GameId"] != DBNull.Value)
				game.GameId = int.Parse(reader["GameId"].ToString());
			if(reader["Genre_id"] != DBNull.Value)
				game.Genre_id = int.Parse(reader["Genre_id"].ToString());
			game.Game_name = reader["Game_name"].ToString();
			if(reader["GameActiveYesNo"] != DBNull.Value)
				game.GameActiveYesNo = bool.Parse(reader["GameActiveYesNo"].ToString());

    gameLists.Add(game);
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

    return gameLists;

    }

    public Game GetGameById(int gameId)
    {

    Game game = new Game();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (gameId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GameId", gameId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGameById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["GameId"] != DBNull.Value)
				game.GameId = int.Parse(reader["GameId"].ToString());
			if(reader["Genre_id"] != DBNull.Value)
				game.Genre_id = int.Parse(reader["Genre_id"].ToString());
			game.Game_name = reader["Game_name"].ToString();
			if(reader["GameActiveYesNo"] != DBNull.Value)
				game.GameActiveYesNo = bool.Parse(reader["GameActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "gameId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(game);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return game;

    }

    public Game InsertGame(Game game)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(game != null)
    {
    if(game.GameId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GameId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Genre_id", game.Genre_id);
parameters.Add(name:"@Game_name", game.Game_name);
parameters.Add(name:"@GameActiveYesNo", game.GameActiveYesNo);

    parameters.Add(name: "@UpdateUserName", game.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",game.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertGameById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    game.ErrID = errID;
    game.ErrText = errText;

    }
    else
    {
    			int gameId = parameters.Get<int>("@GameId");
game.GameId = gameId;
    }

    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "GameId cannot be zero.";
    }

    }
    else
    {
    game = new Game(){
    ErrID = 1,
    ErrText = "Game cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(game);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return game;
    }

    public Game UpdateGame(Game game)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(game != null)
    {

    if(game.GameId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GameId", game.GameId);
parameters.Add(name:"@Genre_id", game.Genre_id);
parameters.Add(name:"@Game_name", game.Game_name);
parameters.Add(name:"@GameActiveYesNo", game.GameActiveYesNo);

    parameters.Add(name: "@UpdateUserName", game.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",game.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateGameById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    game.ErrID = errID;
    game.ErrText = errText;

    }

    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "GameId cannot be zero.";
    }

    }
    else
    {
    game = new Game(){
    ErrID = 1,
    ErrText = "Game cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(game);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return game;
    }

    public Game DeleteGame(int gameId,Game game)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(game != null)
    {

    if(gameId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GameId", gameId);

    parameters.Add(name: "@UpdateUserName", game.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",game.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteGameById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    game.ErrID = errID;
    game.ErrText = errText;
    }
    else
    {
    game.DeleteTrueFalse = true;
    }

    }
    else
    {
    game.ErrID = 1;
    game.ErrText = "gameId cannot be zero.";
    }
    }
    else
    {
    game = new Game(){
    ErrID = 1,
    ErrText = "Game cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(game);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return game;
    }

    private void Errors(Game game)
    {
    game.ErrID = 1;
    game.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  