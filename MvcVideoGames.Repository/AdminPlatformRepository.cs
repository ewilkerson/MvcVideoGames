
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

    
    public partial class AdminPlatformRepository : IPlatformRepository
    {

    #region AdminPlatformRepository

    public IEnumerable<Platform> GetPlatforms()
    {
    List <Platform> platformLists = new List<Platform>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetPlatforms]"))
    {

    while (reader.Read())
    {
    Platform platform = new Platform();
    			if(reader["PlatformId"] != DBNull.Value)
				platform.PlatformId = int.Parse(reader["PlatformId"].ToString());
			platform.Platform_name = reader["Platform_name"].ToString();
			if(reader["PlatformActiveYesNo"] != DBNull.Value)
				platform.PlatformActiveYesNo = bool.Parse(reader["PlatformActiveYesNo"].ToString());

    platformLists.Add(platform);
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

    return platformLists;

    }

    public Platform GetPlatformById(int platformId)
    {

    Platform platform = new Platform();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (platformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PlatformId", platformId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetPlatformById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["PlatformId"] != DBNull.Value)
				platform.PlatformId = int.Parse(reader["PlatformId"].ToString());
			platform.Platform_name = reader["Platform_name"].ToString();
			if(reader["PlatformActiveYesNo"] != DBNull.Value)
				platform.PlatformActiveYesNo = bool.Parse(reader["PlatformActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "platformId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(platform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return platform;

    }

    public Platform InsertPlatform(Platform platform)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(platform != null)
    {
    if(platform.PlatformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PlatformId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Platform_name", platform.Platform_name);
parameters.Add(name:"@PlatformActiveYesNo", platform.PlatformActiveYesNo);

    parameters.Add(name: "@UpdateUserName", platform.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",platform.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertPlatformById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    platform.ErrID = errID;
    platform.ErrText = errText;

    }
    else
    {
    			int platformId = parameters.Get<int>("@PlatformId");
platform.PlatformId = platformId;
    }

    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "PlatformId cannot be zero.";
    }

    }
    else
    {
    platform = new Platform(){
    ErrID = 1,
    ErrText = "Platform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(platform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return platform;
    }

    public Platform UpdatePlatform(Platform platform)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(platform != null)
    {

    if(platform.PlatformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PlatformId", platform.PlatformId);
parameters.Add(name:"@Platform_name", platform.Platform_name);
parameters.Add(name:"@PlatformActiveYesNo", platform.PlatformActiveYesNo);

    parameters.Add(name: "@UpdateUserName", platform.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",platform.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdatePlatformById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    platform.ErrID = errID;
    platform.ErrText = errText;

    }

    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "PlatformId cannot be zero.";
    }

    }
    else
    {
    platform = new Platform(){
    ErrID = 1,
    ErrText = "Platform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(platform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return platform;
    }

    public Platform DeletePlatform(int platformId,Platform platform)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(platform != null)
    {

    if(platformId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PlatformId", platformId);

    parameters.Add(name: "@UpdateUserName", platform.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",platform.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeletePlatformById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    platform.ErrID = errID;
    platform.ErrText = errText;
    }
    else
    {
    platform.DeleteTrueFalse = true;
    }

    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "platformId cannot be zero.";
    }
    }
    else
    {
    platform = new Platform(){
    ErrID = 1,
    ErrText = "Platform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(platform);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return platform;
    }

    private void Errors(Platform platform)
    {
    platform.ErrID = 1;
    platform.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  