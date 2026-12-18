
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

    
    public partial class AdminGamePlatformRepository : IGamePlatformRepository
    {

    #region AdminGamePlatformRepository

    public IEnumerable<GamePlatform> GetGamePlatforms()
    {
    List <GamePlatform> gamePlatformLists = new List<GamePlatform>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePlatforms]"))
    {

    while (reader.Read())
    {
    GamePlatform gamePlatform = new GamePlatform();
    			if(reader["GamePlatformId"] != DBNull.Value)
				gamePlatform.GamePlatformId = int.Parse(reader["GamePlatformId"].ToString());
			if(reader["Game_publisher_id"] != DBNull.Value)
				gamePlatform.Game_publisher_id = int.Parse(reader["Game_publisher_id"].ToString());
			if(reader["Platform_id"] != DBNull.Value)
				gamePlatform.Platform_id = int.Parse(reader["Platform_id"].ToString());
			if(reader["Release_year"] != DBNull.Value)
				gamePlatform.Release_year = int.Parse(reader["Release_year"].ToString());
			if(reader["GamePlatformActiveYesNo"] != DBNull.Value)
				gamePlatform.GamePlatformActiveYesNo = bool.Parse(reader["GamePlatformActiveYesNo"].ToString());

    gamePlatformLists.Add(gamePlatform);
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

    return gamePlatformLists;

    }

    public GamePlatform GetGamePlatformById(int gamePlatformId)
    {

    GamePlatform gamePlatform = new GamePlatform();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (gamePlatformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePlatformId", gamePlatformId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePlatformById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["GamePlatformId"] != DBNull.Value)
				gamePlatform.GamePlatformId = int.Parse(reader["GamePlatformId"].ToString());
			if(reader["Game_publisher_id"] != DBNull.Value)
				gamePlatform.Game_publisher_id = int.Parse(reader["Game_publisher_id"].ToString());
			if(reader["Platform_id"] != DBNull.Value)
				gamePlatform.Platform_id = int.Parse(reader["Platform_id"].ToString());
			if(reader["Release_year"] != DBNull.Value)
				gamePlatform.Release_year = int.Parse(reader["Release_year"].ToString());
			if(reader["GamePlatformActiveYesNo"] != DBNull.Value)
				gamePlatform.GamePlatformActiveYesNo = bool.Parse(reader["GamePlatformActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "gamePlatformId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(gamePlatform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePlatform;

    }

    public GamePlatform InsertGamePlatform(GamePlatform gamePlatform)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePlatform != null)
    {
    if(gamePlatform.GamePlatformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePlatformId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Game_publisher_id", gamePlatform.Game_publisher_id);
parameters.Add(name:"@Platform_id", gamePlatform.Platform_id);
parameters.Add(name:"@Release_year", gamePlatform.Release_year);
parameters.Add(name:"@GamePlatformActiveYesNo", gamePlatform.GamePlatformActiveYesNo);

    parameters.Add(name: "@UpdateUserName", gamePlatform.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePlatform.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertGamePlatformById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePlatform.ErrID = errID;
    gamePlatform.ErrText = errText;

    }
    else
    {
    			int gamePlatformId = parameters.Get<int>("@GamePlatformId");
gamePlatform.GamePlatformId = gamePlatformId;
    }

    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "GamePlatformId cannot be zero.";
    }

    }
    else
    {
    gamePlatform = new GamePlatform(){
    ErrID = 1,
    ErrText = "GamePlatform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePlatform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return gamePlatform;
    }

    public GamePlatform UpdateGamePlatform(GamePlatform gamePlatform)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePlatform != null)
    {

    if(gamePlatform.GamePlatformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePlatformId", gamePlatform.GamePlatformId);
parameters.Add(name:"@Game_publisher_id", gamePlatform.Game_publisher_id);
parameters.Add(name:"@Platform_id", gamePlatform.Platform_id);
parameters.Add(name:"@Release_year", gamePlatform.Release_year);
parameters.Add(name:"@GamePlatformActiveYesNo", gamePlatform.GamePlatformActiveYesNo);

    parameters.Add(name: "@UpdateUserName", gamePlatform.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePlatform.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateGamePlatformById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePlatform.ErrID = errID;
    gamePlatform.ErrText = errText;

    }

    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "GamePlatformId cannot be zero.";
    }

    }
    else
    {
    gamePlatform = new GamePlatform(){
    ErrID = 1,
    ErrText = "GamePlatform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePlatform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePlatform;
    }

    public GamePlatform DeleteGamePlatform(int gamePlatformId,GamePlatform gamePlatform)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePlatform != null)
    {

    if(gamePlatformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePlatformId", gamePlatformId);

    parameters.Add(name: "@UpdateUserName", gamePlatform.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePlatform.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteGamePlatformById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePlatform.ErrID = errID;
    gamePlatform.ErrText = errText;
    }
    else
    {
    gamePlatform.DeleteTrueFalse = true;
    }

    }
    else
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "gamePlatformId cannot be zero.";
    }
    }
    else
    {
    gamePlatform = new GamePlatform(){
    ErrID = 1,
    ErrText = "GamePlatform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePlatform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePlatform;
    }

    private void Errors(GamePlatform gamePlatform)
    {
    gamePlatform.ErrID = 1;
    gamePlatform.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  