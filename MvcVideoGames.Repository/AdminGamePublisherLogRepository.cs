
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

    
    public partial class AdminGamePublisherLogRepository : IGamePublisherLogRepository
    {

    #region AdminGamePublisherLogRepository

    public IEnumerable<GamePublisherLog> GetGamePublisherLogs()
    {
    List <GamePublisherLog> gamePublisherLogLists = new List<GamePublisherLog>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePublisherLogs]"))
    {

    while (reader.Read())
    {
    GamePublisherLog gamePublisherLog = new GamePublisherLog();
    			if(reader["GamePublisherLogID"] != DBNull.Value)
				gamePublisherLog.GamePublisherLogID = int.Parse(reader["GamePublisherLogID"].ToString());
			if(reader["GamePublisherId"] != DBNull.Value)
				gamePublisherLog.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
			gamePublisherLog.LogMessage = reader["LogMessage"].ToString();

    gamePublisherLogLists.Add(gamePublisherLog);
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

    return gamePublisherLogLists;

    }

    public GamePublisherLog GetGamePublisherLogById(int gamePublisherLogID)
    {

    GamePublisherLog gamePublisherLog = new GamePublisherLog();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (gamePublisherLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherLogID", gamePublisherLogID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePublisherLogById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["GamePublisherLogID"] != DBNull.Value)
				gamePublisherLog.GamePublisherLogID = int.Parse(reader["GamePublisherLogID"].ToString());
			if(reader["GamePublisherId"] != DBNull.Value)
				gamePublisherLog.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
			gamePublisherLog.LogMessage = reader["LogMessage"].ToString();

    }
    }
    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "gamePublisherLogID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisherLog;

    }

    public GamePublisherLog InsertGamePublisherLog(GamePublisherLog gamePublisherLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisherLog != null)
    {
    if(gamePublisherLog.GamePublisherLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherLogID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@GamePublisherId", gamePublisherLog.GamePublisherId);
parameters.Add(name:"@LogMessage", gamePublisherLog.LogMessage);

    parameters.Add(name: "@UpdateUserName", gamePublisherLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisherLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertGamePublisherLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisherLog.ErrID = errID;
    gamePublisherLog.ErrText = errText;

    }
    else
    {
    			int gamePublisherLogID = parameters.Get<int>("@GamePublisherLogID");
gamePublisherLog.GamePublisherLogID = gamePublisherLogID;
    }

    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "GamePublisherLogID cannot be zero.";
    }

    }
    else
    {
    gamePublisherLog = new GamePublisherLog(){
    ErrID = 1,
    ErrText = "GamePublisherLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return gamePublisherLog;
    }

    public GamePublisherLog UpdateGamePublisherLog(GamePublisherLog gamePublisherLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisherLog != null)
    {

    if(gamePublisherLog.GamePublisherLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherLogID", gamePublisherLog.GamePublisherLogID);
parameters.Add(name:"@GamePublisherId", gamePublisherLog.GamePublisherId);
parameters.Add(name:"@LogMessage", gamePublisherLog.LogMessage);

    parameters.Add(name: "@UpdateUserName", gamePublisherLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisherLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateGamePublisherLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisherLog.ErrID = errID;
    gamePublisherLog.ErrText = errText;

    }

    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "GamePublisherLogID cannot be zero.";
    }

    }
    else
    {
    gamePublisherLog = new GamePublisherLog(){
    ErrID = 1,
    ErrText = "GamePublisherLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisherLog;
    }

    public GamePublisherLog DeleteGamePublisherLog(int gamePublisherLogID,GamePublisherLog gamePublisherLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisherLog != null)
    {

    if(gamePublisherLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherLogID", gamePublisherLogID);

    parameters.Add(name: "@UpdateUserName", gamePublisherLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisherLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteGamePublisherLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisherLog.ErrID = errID;
    gamePublisherLog.ErrText = errText;
    }
    else
    {
    gamePublisherLog.DeleteTrueFalse = true;
    }

    }
    else
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "gamePublisherLogID cannot be zero.";
    }
    }
    else
    {
    gamePublisherLog = new GamePublisherLog(){
    ErrID = 1,
    ErrText = "GamePublisherLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisherLog;
    }

    private void Errors(GamePublisherLog gamePublisherLog)
    {
    gamePublisherLog.ErrID = 1;
    gamePublisherLog.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  