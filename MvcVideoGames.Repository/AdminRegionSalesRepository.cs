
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

    
    public partial class AdminRegionSalesRepository : IRegionSalesRepository
    {

    #region AdminRegionSalesRepository

    public IEnumerable<RegionSales> GetRegionSaless()
    {
    List <RegionSales> regionSalesLists = new List<RegionSales>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRegionSaless]"))
    {

    while (reader.Read())
    {
    RegionSales regionSales = new RegionSales();
    			if(reader["RegionSalesId"] != DBNull.Value)
				regionSales.RegionSalesId = int.Parse(reader["RegionSalesId"].ToString());
			if(reader["Region_id"] != DBNull.Value)
				regionSales.Region_id = int.Parse(reader["Region_id"].ToString());
			if(reader["Game_platform_id"] != DBNull.Value)
				regionSales.Game_platform_id = int.Parse(reader["Game_platform_id"].ToString());
			if(reader["Num_sales"] != DBNull.Value)
				regionSales.Num_sales = decimal.Parse(reader["Num_sales"].ToString());
			if(reader["RegionSalesActiveYesNo"] != DBNull.Value)
				regionSales.RegionSalesActiveYesNo = bool.Parse(reader["RegionSalesActiveYesNo"].ToString());

    regionSalesLists.Add(regionSales);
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

    return regionSalesLists;

    }

    public RegionSales GetRegionSalesById(int regionSalesId)
    {

    RegionSales regionSales = new RegionSales();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (regionSalesId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionSalesId", regionSalesId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRegionSalesById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["RegionSalesId"] != DBNull.Value)
				regionSales.RegionSalesId = int.Parse(reader["RegionSalesId"].ToString());
			if(reader["Region_id"] != DBNull.Value)
				regionSales.Region_id = int.Parse(reader["Region_id"].ToString());
			if(reader["Game_platform_id"] != DBNull.Value)
				regionSales.Game_platform_id = int.Parse(reader["Game_platform_id"].ToString());
			if(reader["Num_sales"] != DBNull.Value)
				regionSales.Num_sales = decimal.Parse(reader["Num_sales"].ToString());
			if(reader["RegionSalesActiveYesNo"] != DBNull.Value)
				regionSales.RegionSalesActiveYesNo = bool.Parse(reader["RegionSalesActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "regionSalesId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(regionSales);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return regionSales;

    }

    public RegionSales InsertRegionSales(RegionSales regionSales)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(regionSales != null)
    {
    if(regionSales.RegionSalesId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionSalesId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Region_id", regionSales.Region_id);
parameters.Add(name:"@Game_platform_id", regionSales.Game_platform_id);
parameters.Add(name:"@Num_sales", regionSales.Num_sales);
parameters.Add(name:"@RegionSalesActiveYesNo", regionSales.RegionSalesActiveYesNo);

    parameters.Add(name: "@UpdateUserName", regionSales.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",regionSales.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertRegionSalesById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    regionSales.ErrID = errID;
    regionSales.ErrText = errText;

    }
    else
    {
    			int regionSalesId = parameters.Get<int>("@RegionSalesId");
regionSales.RegionSalesId = regionSalesId;
    }

    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "RegionSalesId cannot be zero.";
    }

    }
    else
    {
    regionSales = new RegionSales(){
    ErrID = 1,
    ErrText = "RegionSales cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(regionSales);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return regionSales;
    }

    public RegionSales UpdateRegionSales(RegionSales regionSales)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(regionSales != null)
    {

    if(regionSales.RegionSalesId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionSalesId", regionSales.RegionSalesId);
parameters.Add(name:"@Region_id", regionSales.Region_id);
parameters.Add(name:"@Game_platform_id", regionSales.Game_platform_id);
parameters.Add(name:"@Num_sales", regionSales.Num_sales);
parameters.Add(name:"@RegionSalesActiveYesNo", regionSales.RegionSalesActiveYesNo);

    parameters.Add(name: "@UpdateUserName", regionSales.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",regionSales.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateRegionSalesById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    regionSales.ErrID = errID;
    regionSales.ErrText = errText;

    }

    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "RegionSalesId cannot be zero.";
    }

    }
    else
    {
    regionSales = new RegionSales(){
    ErrID = 1,
    ErrText = "RegionSales cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(regionSales);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return regionSales;
    }

    public RegionSales DeleteRegionSales(int regionSalesId,RegionSales regionSales)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(regionSales != null)
    {

    if(regionSalesId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RegionSalesId", regionSalesId);

    parameters.Add(name: "@UpdateUserName", regionSales.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",regionSales.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteRegionSalesById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    regionSales.ErrID = errID;
    regionSales.ErrText = errText;
    }
    else
    {
    regionSales.DeleteTrueFalse = true;
    }

    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "regionSalesId cannot be zero.";
    }
    }
    else
    {
    regionSales = new RegionSales(){
    ErrID = 1,
    ErrText = "RegionSales cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(regionSales);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return regionSales;
    }

    private void Errors(RegionSales regionSales)
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  