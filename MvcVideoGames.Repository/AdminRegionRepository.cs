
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

    
    public partial class AdminRegionRepository : IRegionRepository
    {

    #region AdminRegionRepository

    public IEnumerable<Region> GetRegions()
    {
    List <Region> regionLists = new List<Region>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRegions]"))
    {

    while (reader.Read())
    {
    Region region = new Region();
    			if(reader["RegionId"] != DBNull.Value)
				region.RegionId = int.Parse(reader["RegionId"].ToString());
			region.Region_name = reader["Region_name"].ToString();
			if(reader["RegionActiveYesNo"] != DBNull.Value)
				region.RegionActiveYesNo = bool.Parse(reader["RegionActiveYesNo"].ToString());

    regionLists.Add(region);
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

    return regionLists;

    }

    public Region GetRegionById(int regionId)
    {

    Region region = new Region();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (regionId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionId", regionId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRegionById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["RegionId"] != DBNull.Value)
				region.RegionId = int.Parse(reader["RegionId"].ToString());
			region.Region_name = reader["Region_name"].ToString();
			if(reader["RegionActiveYesNo"] != DBNull.Value)
				region.RegionActiveYesNo = bool.Parse(reader["RegionActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "regionId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(region);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return region;

    }

    public Region InsertRegion(Region region)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(region != null)
    {
    if(region.RegionId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Region_name", region.Region_name);
parameters.Add(name:"@RegionActiveYesNo", region.RegionActiveYesNo);

    parameters.Add(name: "@UpdateUserName", region.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",region.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertRegionById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    region.ErrID = errID;
    region.ErrText = errText;

    }
    else
    {
    			int regionId = parameters.Get<int>("@RegionId");
region.RegionId = regionId;
    }

    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "RegionId cannot be zero.";
    }

    }
    else
    {
    region = new Region(){
    ErrID = 1,
    ErrText = "Region cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(region);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return region;
    }

    public Region UpdateRegion(Region region)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(region != null)
    {

    if(region.RegionId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionId", region.RegionId);
parameters.Add(name:"@Region_name", region.Region_name);
parameters.Add(name:"@RegionActiveYesNo", region.RegionActiveYesNo);

    parameters.Add(name: "@UpdateUserName", region.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",region.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateRegionById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    region.ErrID = errID;
    region.ErrText = errText;

    }

    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "RegionId cannot be zero.";
    }

    }
    else
    {
    region = new Region(){
    ErrID = 1,
    ErrText = "Region cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(region);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return region;
    }

    public Region DeleteRegion(int regionId,Region region)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(region != null)
    {

    if(regionId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionId", regionId);

    parameters.Add(name: "@UpdateUserName", region.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",region.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteRegionById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    region.ErrID = errID;
    region.ErrText = errText;
    }
    else
    {
    region.DeleteTrueFalse = true;
    }

    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "regionId cannot be zero.";
    }
    }
    else
    {
    region = new Region(){
    ErrID = 1,
    ErrText = "Region cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(region);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return region;
    }

    private void Errors(Region region)
    {
    region.ErrID = 1;
    region.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  