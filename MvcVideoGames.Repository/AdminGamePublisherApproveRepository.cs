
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

    
    public partial class AdminGamePublisherApproveRepository : IGamePublisherApproveRepository
    {

    #region AdminGamePublisherApproveRepository

    public IEnumerable<GamePublisherApprove> GetGamePublisherApproves()
    {
    List <GamePublisherApprove> gamePublisherApproveLists = new List<GamePublisherApprove>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePublisherApproves]"))
    {

    while (reader.Read())
    {
    GamePublisherApprove gamePublisherApprove = new GamePublisherApprove();
    			if(reader["GamePublisherApproveID"] != DBNull.Value)
				gamePublisherApprove.GamePublisherApproveID = int.Parse(reader["GamePublisherApproveID"].ToString());
			if(reader["GamePublisherId"] != DBNull.Value)
				gamePublisherApprove.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
			if(reader["UserInfoID"] != DBNull.Value)
				gamePublisherApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());
			gamePublisherApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

    gamePublisherApproveLists.Add(gamePublisherApprove);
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

    return gamePublisherApproveLists;

    }

    public GamePublisherApprove GetGamePublisherApproveById(int gamePublisherApproveID)
    {

    GamePublisherApprove gamePublisherApprove = new GamePublisherApprove();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (gamePublisherApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherApproveID", gamePublisherApproveID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePublisherApproveById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["GamePublisherApproveID"] != DBNull.Value)
				gamePublisherApprove.GamePublisherApproveID = int.Parse(reader["GamePublisherApproveID"].ToString());
			if(reader["GamePublisherId"] != DBNull.Value)
				gamePublisherApprove.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
			if(reader["UserInfoID"] != DBNull.Value)
				gamePublisherApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());
			gamePublisherApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

    }
    }
    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "gamePublisherApproveID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisherApprove;

    }

    public GamePublisherApprove InsertGamePublisherApprove(GamePublisherApprove gamePublisherApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisherApprove != null)
    {
    if(gamePublisherApprove.GamePublisherApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherApproveID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@GamePublisherId", gamePublisherApprove.GamePublisherId);
parameters.Add(name:"@UserInfoID", gamePublisherApprove.UserInfoID);
parameters.Add(name:"@UserInfoJobTitle", gamePublisherApprove.UserInfoJobTitle);

    parameters.Add(name: "@UpdateUserName", gamePublisherApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisherApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertGamePublisherApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisherApprove.ErrID = errID;
    gamePublisherApprove.ErrText = errText;

    }
    else
    {
    			int gamePublisherApproveID = parameters.Get<int>("@GamePublisherApproveID");
gamePublisherApprove.GamePublisherApproveID = gamePublisherApproveID;
    }

    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "GamePublisherApproveID cannot be zero.";
    }

    }
    else
    {
    gamePublisherApprove = new GamePublisherApprove(){
    ErrID = 1,
    ErrText = "GamePublisherApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return gamePublisherApprove;
    }

    public GamePublisherApprove UpdateGamePublisherApprove(GamePublisherApprove gamePublisherApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisherApprove != null)
    {

    if(gamePublisherApprove.GamePublisherApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherApproveID", gamePublisherApprove.GamePublisherApproveID);
parameters.Add(name:"@GamePublisherId", gamePublisherApprove.GamePublisherId);
parameters.Add(name:"@UserInfoID", gamePublisherApprove.UserInfoID);
parameters.Add(name:"@UserInfoJobTitle", gamePublisherApprove.UserInfoJobTitle);

    parameters.Add(name: "@UpdateUserName", gamePublisherApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisherApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateGamePublisherApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisherApprove.ErrID = errID;
    gamePublisherApprove.ErrText = errText;

    }

    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "GamePublisherApproveID cannot be zero.";
    }

    }
    else
    {
    gamePublisherApprove = new GamePublisherApprove(){
    ErrID = 1,
    ErrText = "GamePublisherApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisherApprove;
    }

    public GamePublisherApprove DeleteGamePublisherApprove(int gamePublisherApproveID,GamePublisherApprove gamePublisherApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisherApprove != null)
    {

    if(gamePublisherApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherApproveID", gamePublisherApproveID);

    parameters.Add(name: "@UpdateUserName", gamePublisherApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisherApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteGamePublisherApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisherApprove.ErrID = errID;
    gamePublisherApprove.ErrText = errText;
    }
    else
    {
    gamePublisherApprove.DeleteTrueFalse = true;
    }

    }
    else
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "gamePublisherApproveID cannot be zero.";
    }
    }
    else
    {
    gamePublisherApprove = new GamePublisherApprove(){
    ErrID = 1,
    ErrText = "GamePublisherApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisherApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisherApprove;
    }

    private void Errors(GamePublisherApprove gamePublisherApprove)
    {
    gamePublisherApprove.ErrID = 1;
    gamePublisherApprove.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  