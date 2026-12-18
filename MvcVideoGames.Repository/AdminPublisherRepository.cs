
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

    
    public partial class AdminPublisherRepository : IPublisherRepository
    {

    #region AdminPublisherRepository

    public IEnumerable<Publisher> GetPublishers()
    {
    List <Publisher> publisherLists = new List<Publisher>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetPublishers]"))
    {

    while (reader.Read())
    {
    Publisher publisher = new Publisher();
    			if(reader["PublisherId"] != DBNull.Value)
				publisher.PublisherId = int.Parse(reader["PublisherId"].ToString());
			publisher.Publisher_name = reader["Publisher_name"].ToString();
			if(reader["PublisherActiveYesNo"] != DBNull.Value)
				publisher.PublisherActiveYesNo = bool.Parse(reader["PublisherActiveYesNo"].ToString());

    publisherLists.Add(publisher);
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

    return publisherLists;

    }

    public Publisher GetPublisherById(int publisherId)
    {

    Publisher publisher = new Publisher();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (publisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PublisherId", publisherId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetPublisherById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["PublisherId"] != DBNull.Value)
				publisher.PublisherId = int.Parse(reader["PublisherId"].ToString());
			publisher.Publisher_name = reader["Publisher_name"].ToString();
			if(reader["PublisherActiveYesNo"] != DBNull.Value)
				publisher.PublisherActiveYesNo = bool.Parse(reader["PublisherActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "publisherId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(publisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return publisher;

    }

    public Publisher InsertPublisher(Publisher publisher)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(publisher != null)
    {
    if(publisher.PublisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PublisherId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Publisher_name", publisher.Publisher_name);
parameters.Add(name:"@PublisherActiveYesNo", publisher.PublisherActiveYesNo);

    parameters.Add(name: "@UpdateUserName", publisher.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",publisher.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertPublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    publisher.ErrID = errID;
    publisher.ErrText = errText;

    }
    else
    {
    			int publisherId = parameters.Get<int>("@PublisherId");
publisher.PublisherId = publisherId;
    }

    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "PublisherId cannot be zero.";
    }

    }
    else
    {
    publisher = new Publisher(){
    ErrID = 1,
    ErrText = "Publisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(publisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return publisher;
    }

    public Publisher UpdatePublisher(Publisher publisher)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(publisher != null)
    {

    if(publisher.PublisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PublisherId", publisher.PublisherId);
parameters.Add(name:"@Publisher_name", publisher.Publisher_name);
parameters.Add(name:"@PublisherActiveYesNo", publisher.PublisherActiveYesNo);

    parameters.Add(name: "@UpdateUserName", publisher.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",publisher.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdatePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    publisher.ErrID = errID;
    publisher.ErrText = errText;

    }

    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "PublisherId cannot be zero.";
    }

    }
    else
    {
    publisher = new Publisher(){
    ErrID = 1,
    ErrText = "Publisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(publisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return publisher;
    }

    public Publisher DeletePublisher(int publisherId,Publisher publisher)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(publisher != null)
    {

    if(publisherId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@PublisherId", publisherId);

    parameters.Add(name: "@UpdateUserName", publisher.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",publisher.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeletePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    publisher.ErrID = errID;
    publisher.ErrText = errText;
    }
    else
    {
    publisher.DeleteTrueFalse = true;
    }

    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "publisherId cannot be zero.";
    }
    }
    else
    {
    publisher = new Publisher(){
    ErrID = 1,
    ErrText = "Publisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(publisher);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return publisher;
    }

    private void Errors(Publisher publisher)
    {
    publisher.ErrID = 1;
    publisher.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  