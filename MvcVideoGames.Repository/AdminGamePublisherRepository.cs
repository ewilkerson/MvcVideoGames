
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

    
    public partial class AdminGamePublisherRepository : IGamePublisherRepository
    {

    #region AdminGamePublisherRepository

    public IEnumerable<GamePublisher> GetGamePublishers()
    {
    List <GamePublisher> gamePublisherLists = new List<GamePublisher>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePublishers]"))
    {

    while (reader.Read())
    {
    GamePublisher gamePublisher = new GamePublisher();
    			if(reader["GamePublisherId"] != DBNull.Value)
				gamePublisher.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
			if(reader["GamePublisherUserInfoStatusID"] != DBNull.Value)
				gamePublisher.GamePublisherUserInfoStatusID = int.Parse(reader["GamePublisherUserInfoStatusID"].ToString());
			if(reader["GamePublisherUserInfoCompanyID"] != DBNull.Value)
				gamePublisher.GamePublisherUserInfoCompanyID = int.Parse(reader["GamePublisherUserInfoCompanyID"].ToString());
			if(reader["GameId"] != DBNull.Value)
				gamePublisher.GameId = int.Parse(reader["GameId"].ToString());
			if(reader["PublisherId"] != DBNull.Value)
				gamePublisher.PublisherId = int.Parse(reader["PublisherId"].ToString());
			if(reader["GamePublisherActiveYesNo"] != DBNull.Value)
				gamePublisher.GamePublisherActiveYesNo = bool.Parse(reader["GamePublisherActiveYesNo"].ToString());

    gamePublisherLists.Add(gamePublisher);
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

    return gamePublisherLists;

    }

    public GamePublisher GetGamePublisherById(int gamePublisherId)
    {

    GamePublisher gamePublisher = new GamePublisher();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (gamePublisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherId", gamePublisherId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGamePublisherById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["GamePublisherId"] != DBNull.Value)
				gamePublisher.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
			if(reader["GamePublisherUserInfoStatusID"] != DBNull.Value)
				gamePublisher.GamePublisherUserInfoStatusID = int.Parse(reader["GamePublisherUserInfoStatusID"].ToString());
			if(reader["GamePublisherUserInfoCompanyID"] != DBNull.Value)
				gamePublisher.GamePublisherUserInfoCompanyID = int.Parse(reader["GamePublisherUserInfoCompanyID"].ToString());
			if(reader["GameId"] != DBNull.Value)
				gamePublisher.GameId = int.Parse(reader["GameId"].ToString());
			if(reader["PublisherId"] != DBNull.Value)
				gamePublisher.PublisherId = int.Parse(reader["PublisherId"].ToString());
			if(reader["GamePublisherActiveYesNo"] != DBNull.Value)
				gamePublisher.GamePublisherActiveYesNo = bool.Parse(reader["GamePublisherActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "gamePublisherId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisher;

    }

    public GamePublisher InsertGamePublisher(GamePublisher gamePublisher)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisher != null)
    {
    if(gamePublisher.GamePublisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@GamePublisherUserInfoStatusID", gamePublisher.GamePublisherUserInfoStatusID);
parameters.Add(name:"@GamePublisherUserInfoCompanyID", gamePublisher.GamePublisherUserInfoCompanyID);
parameters.Add(name:"@GameId", gamePublisher.GameId);
parameters.Add(name:"@PublisherId", gamePublisher.PublisherId);
parameters.Add(name:"@GamePublisherActiveYesNo", gamePublisher.GamePublisherActiveYesNo);

    parameters.Add(name: "@UpdateUserName", gamePublisher.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisher.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisher.ErrID = errID;
    gamePublisher.ErrText = errText;

    }
    else
    {
    			int gamePublisherId = parameters.Get<int>("@GamePublisherId");
gamePublisher.GamePublisherId = gamePublisherId;
    }

    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "GamePublisherId cannot be zero.";
    }

    }
    else
    {
    gamePublisher = new GamePublisher(){
    ErrID = 1,
    ErrText = "GamePublisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return gamePublisher;
    }

    public GamePublisher UpdateGamePublisher(GamePublisher gamePublisher)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisher != null)
    {

    if(gamePublisher.GamePublisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherId", gamePublisher.GamePublisherId);
parameters.Add(name:"@GamePublisherUserInfoStatusID", gamePublisher.GamePublisherUserInfoStatusID);
parameters.Add(name:"@GamePublisherUserInfoCompanyID", gamePublisher.GamePublisherUserInfoCompanyID);
parameters.Add(name:"@GameId", gamePublisher.GameId);
parameters.Add(name:"@PublisherId", gamePublisher.PublisherId);
parameters.Add(name:"@GamePublisherActiveYesNo", gamePublisher.GamePublisherActiveYesNo);

    parameters.Add(name: "@UpdateUserName", gamePublisher.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisher.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisher.ErrID = errID;
    gamePublisher.ErrText = errText;

    }

    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "GamePublisherId cannot be zero.";
    }

    }
    else
    {
    gamePublisher = new GamePublisher(){
    ErrID = 1,
    ErrText = "GamePublisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisher;
    }

    public GamePublisher DeleteGamePublisher(int gamePublisherId,GamePublisher gamePublisher)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gamePublisher != null)
    {

    if(gamePublisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GamePublisherId", gamePublisherId);

    parameters.Add(name: "@UpdateUserName", gamePublisher.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gamePublisher.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gamePublisher.ErrID = errID;
    gamePublisher.ErrText = errText;
    }
    else
    {
    gamePublisher.DeleteTrueFalse = true;
    }

    }
    else
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "gamePublisherId cannot be zero.";
    }
    }
    else
    {
    gamePublisher = new GamePublisher(){
    ErrID = 1,
    ErrText = "GamePublisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gamePublisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gamePublisher;
    }

    private void Errors(GamePublisher gamePublisher)
    {
    gamePublisher.ErrID = 1;
    gamePublisher.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  