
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


    public partial class AdminViewGamePublisherRepository : IViewGamePublisherRepository
    {

        #region AdminViewGamePublisherRepository

        public IEnumerable<ViewGamePublisher> GetViewGamePublishers(int userInfoID)
        {
            List<ViewGamePublisher> viewGamePublisherLists = new List<ViewGamePublisher>();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (userInfoID != 0)
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@UserInfoID", userInfoID);

                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewGamePublishersById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                ViewGamePublisher viewGamePublisher = new ViewGamePublisher();
                                if (reader["GamePublisherId"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
                                if (reader["GamePublisherUserInfoStatusID"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherUserInfoStatusID = int.Parse(reader["GamePublisherUserInfoStatusID"].ToString());
                                if (reader["GamePublisherUserInfoCompanyID"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherUserInfoCompanyID = int.Parse(reader["GamePublisherUserInfoCompanyID"].ToString());
                                if (reader["GameId"] != DBNull.Value)
                                    viewGamePublisher.GameId = int.Parse(reader["GameId"].ToString());
                                if (reader["PublisherId"] != DBNull.Value)
                                    viewGamePublisher.PublisherId = int.Parse(reader["PublisherId"].ToString());
                                if (reader["GamePublisherActiveYesNo"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherActiveYesNo = bool.Parse(reader["GamePublisherActiveYesNo"].ToString());
                                viewGamePublisher.UserInfoCompanyName = reader["UserInfoCompanyName"].ToString();
                                viewGamePublisher.UserInfoStatusName = reader["UserInfoStatusName"].ToString();
                                viewGamePublisher.Game_name = reader["Game_name"].ToString();
                                viewGamePublisher.Publisher_name = reader["Publisher_name"].ToString();

                                viewGamePublisherLists.Add(viewGamePublisher);
                            }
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

            return viewGamePublisherLists;

        }

        public IEnumerable<GamePublisherApprove> GetViewGamePublisherApprovesById(int gamePublisherId)
        {

            List<GamePublisherApprove> gamepublisherApproveLists = new List<GamePublisherApprove>();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (gamePublisherId != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@GamePublisherId", gamePublisherId);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewGamePublisherApprovesById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                GamePublisherApprove gamepublisherApprove = new GamePublisherApprove();
                                if (reader["GamePublisherApproveID"] != DBNull.Value)
                                    gamepublisherApprove.GamePublisherApproveID = int.Parse(reader["GamePublisherApproveID"].ToString());
                                if (reader["GamePublisherId"] != DBNull.Value)
                                    gamepublisherApprove.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());

                                if (reader["UserInfoID"] != DBNull.Value)
                                    gamepublisherApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());

                                gamepublisherApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

                                gamepublisherApprove.CreateFullName = reader["CreateFullName"].ToString();

                                if (reader["CreateDate"] != DBNull.Value)
                                    gamepublisherApprove.CreateDate = DateTime.Parse(reader["CreateDate"].ToString());

                                gamepublisherApproveLists.Add(gamepublisherApprove);
                            }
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

            return gamepublisherApproveLists;

        }

        public IEnumerable<GamePublisherLog> GetViewGamePublisherLogsById(int gamePublisherId)
        {

            List<GamePublisherLog> gamepublisherLogLists = new List<GamePublisherLog>();
            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (gamePublisherId != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@GamePublisherId", gamePublisherId);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewGamePublisherLogsById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                GamePublisherLog gamepublisherLog = new GamePublisherLog();
                                if (reader["GamePublisherLogID"] != DBNull.Value)
                                    gamepublisherLog.GamePublisherLogID = int.Parse(reader["GamePublisherLogID"].ToString());
                                if (reader["GamePublisherId"] != DBNull.Value)
                                    gamepublisherLog.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
                                gamepublisherLog.LogMessage = reader["LogMessage"].ToString();
                                gamepublisherLog.CreateFullName = reader["CreateFullName"].ToString();
                                if (reader["CreateDate"] != DBNull.Value)
                                    gamepublisherLog.CreateDate = DateTime.Parse(reader["CreateDate"].ToString());

                                gamepublisherLogLists.Add(gamepublisherLog);
                            }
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

            return gamepublisherLogLists;

        }

        public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
        {
            IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();

            if (userInfoID != 0)
            {
                LoadUserInfoStringRepository loadUserInfoStringRepository = new LoadUserInfoStringRepository();
                userInfoUserInfoCompanyXrefLists = loadUserInfoStringRepository.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
            }

            return userInfoUserInfoCompanyXrefLists;

        }


        public ViewGamePublisher GetViewGamePublisherById(int gamePublisherId)
        {

            ViewGamePublisher viewGamePublisher = new ViewGamePublisher();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (gamePublisherId != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@GamePublisherId", gamePublisherId);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewGamePublisherById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {
                            if (reader.Read())
                            {
                                if (reader["GamePublisherId"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherId = int.Parse(reader["GamePublisherId"].ToString());
                                if (reader["GamePublisherUserInfoStatusID"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherUserInfoStatusID = int.Parse(reader["GamePublisherUserInfoStatusID"].ToString());
                                if (reader["GamePublisherUserInfoCompanyID"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherUserInfoCompanyID = int.Parse(reader["GamePublisherUserInfoCompanyID"].ToString());
                                if (reader["GameId"] != DBNull.Value)
                                    viewGamePublisher.GameId = int.Parse(reader["GameId"].ToString());
                                if (reader["PublisherId"] != DBNull.Value)
                                    viewGamePublisher.PublisherId = int.Parse(reader["PublisherId"].ToString());
                                if (reader["GamePublisherActiveYesNo"] != DBNull.Value)
                                    viewGamePublisher.GamePublisherActiveYesNo = bool.Parse(reader["GamePublisherActiveYesNo"].ToString());
                                viewGamePublisher.UserInfoCompanyName = reader["UserInfoCompanyName"].ToString();
                                viewGamePublisher.UserInfoStatusName = reader["UserInfoStatusName"].ToString();
                                viewGamePublisher.Game_name = reader["Game_name"].ToString();
                                viewGamePublisher.Publisher_name = reader["Publisher_name"].ToString();

                            }
                        }

                    }
                    else
                    {
                        viewGamePublisher.ErrID = 1;
                        viewGamePublisher.ErrText = "gamePublisherId cannot be zero.";
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewGamePublisher);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewGamePublisher;

        }

        public ViewGamePublisher InsertViewGamePublisher(ViewGamePublisher viewGamePublisher)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewGamePublisher != null)
                    {
                        if (viewGamePublisher.GamePublisherId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@GamePublisherId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@GamePublisherUserInfoStatusID", viewGamePublisher.GamePublisherUserInfoStatusID);
                            parameters.Add(name: "@GamePublisherUserInfoCompanyID", viewGamePublisher.GamePublisherUserInfoCompanyID);
                            parameters.Add(name: "@GameId", viewGamePublisher.GameId);
                            parameters.Add(name: "@PublisherId", viewGamePublisher.PublisherId);
                            parameters.Add(name: "@GamePublisherActiveYesNo", viewGamePublisher.GamePublisherActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewGamePublisher.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewGamePublisher.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminInsertViewGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewGamePublisher.ErrID = errID;
                                viewGamePublisher.ErrText = errText;

                            }
                            else
                            {
                                int gamePublisherId = parameters.Get<int>("@GamePublisherId");
                                viewGamePublisher.GamePublisherId = gamePublisherId;
                            }

                        }
                        else
                        {
                            viewGamePublisher.ErrID = 1;
                            viewGamePublisher.ErrText = "GamePublisherId cannot be zero.";
                        }

                    }
                    else
                    {
                        viewGamePublisher = new ViewGamePublisher()
                        {
                            ErrID = 1,
                            ErrText = "ViewGamePublisher cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewGamePublisher);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewGamePublisher;
        }

        public ViewGamePublisher UpdateViewGamePublisher(ViewGamePublisher viewGamePublisher)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewGamePublisher != null)
                    {

                        if (viewGamePublisher.GamePublisherId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@GamePublisherId", viewGamePublisher.GamePublisherId);
                            parameters.Add(name: "@GamePublisherUserInfoStatusID", viewGamePublisher.GamePublisherUserInfoStatusID);
                            parameters.Add(name: "@GamePublisherUserInfoCompanyID", viewGamePublisher.GamePublisherUserInfoCompanyID);
                            parameters.Add(name: "@GameId", viewGamePublisher.GameId);
                            parameters.Add(name: "@PublisherId", viewGamePublisher.PublisherId);
                            parameters.Add(name: "@GamePublisherActiveYesNo", viewGamePublisher.GamePublisherActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewGamePublisher.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewGamePublisher.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminUpdateViewGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewGamePublisher.ErrID = errID;
                                viewGamePublisher.ErrText = errText;

                            }

                        }
                        else
                        {
                            viewGamePublisher.ErrID = 1;
                            viewGamePublisher.ErrText = "GamePublisherId cannot be zero.";
                        }

                    }
                    else
                    {
                        viewGamePublisher = new ViewGamePublisher()
                        {
                            ErrID = 1,
                            ErrText = "ViewGamePublisher cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewGamePublisher);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewGamePublisher;
        }

        public ViewGamePublisher SignedUnsignedUpdateViewGamePublisher(ViewGamePublisher viewGamePublisher)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewGamePublisher != null)
                    {

                        if (viewGamePublisher.GamePublisherId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@GamePublisherId", viewGamePublisher.GamePublisherId);
                            parameters.Add(name: "@GamePublisherUserInfoStatusID", viewGamePublisher.GamePublisherUserInfoStatusID);
                            parameters.Add(name: "@GamePublisherUserInfoCompanyID", viewGamePublisher.GamePublisherUserInfoCompanyID);
                            parameters.Add(name: "@GameId", viewGamePublisher.GameId);
                            parameters.Add(name: "@PublisherId", viewGamePublisher.PublisherId);
                            parameters.Add(name: "@GamePublisherActiveYesNo", viewGamePublisher.GamePublisherActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewGamePublisher.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewGamePublisher.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminUpdateViewGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewGamePublisher.ErrID = errID;
                                viewGamePublisher.ErrText = errText;

                            }
                            else
                            {
                                string memoMessage = parameters.Get<string>(name: "@NoteMessage");
                                viewGamePublisher.NoteMessage = memoMessage;
                            }

                        }
                        else
                        {
                            viewGamePublisher.ErrID = 1;
                            viewGamePublisher.ErrText = "GamePublisherId cannot be zero.";
                        }

                    }
                    else
                    {
                        viewGamePublisher = new ViewGamePublisher()
                        {
                            ErrID = 1,
                            ErrText = "ViewGamePublisher cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewGamePublisher);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewGamePublisher;
        }

        public ViewGamePublisher ApproveCompeteRejectRevokeViewGamePublisher(ViewGamePublisher viewGamePublisher, string noteMessage)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewGamePublisher != null)
                    {

                        if (viewGamePublisher.GamePublisherId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@GamePublisherId", viewGamePublisher.GamePublisherId);

                            parameters.Add(name: "@UserInfoID", viewGamePublisher._UserInfoID);
                            parameters.Add(name: "@UserInfoJobTitle", viewGamePublisher._UserInfoJobTitle);
                            parameters.Add(name: "@GamePublisherUserInfoStatusID", viewGamePublisher.GamePublisherUserInfoStatusID);
                            parameters.Add(name: "@Message", noteMessage);
                            parameters.Add(name: "@UpdateUserName", viewGamePublisher.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewGamePublisher.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminApproveCompeteRejectRevokeViewGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewGamePublisher.ErrID = errID;
                                viewGamePublisher.ErrText = errText;

                            }
                            else
                            {
                                string memoMessage = parameters.Get<string>(name: "@NoteMessage");
                                viewGamePublisher.NoteMessage = memoMessage;

                            }

                        }
                        else
                        {
                            viewGamePublisher.ErrID = 1;
                            viewGamePublisher.ErrText = "GamePublisherId cannot be zero.";
                        }

                    }
                    else
                    {
                        viewGamePublisher = new ViewGamePublisher()
                        {
                            ErrID = 1,
                            ErrText = "ViewGamePublisher cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewGamePublisher);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewGamePublisher;
        }


        public ViewGamePublisher DeleteViewGamePublisher(int gamePublisherId, ViewGamePublisher viewGamePublisher)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewGamePublisher != null)
                    {

                        if (gamePublisherId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@GamePublisherId", gamePublisherId);

                            parameters.Add(name: "@UpdateUserName", viewGamePublisher.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewGamePublisher.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminDeleteViewGamePublisherById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewGamePublisher.ErrID = errID;
                                viewGamePublisher.ErrText = errText;
                            }
                            else
                            {
                                viewGamePublisher.DeleteTrueFalse = true;
                            }

                        }
                        else
                        {
                            viewGamePublisher.ErrID = 1;
                            viewGamePublisher.ErrText = "gamePublisherId cannot be zero.";
                        }
                    }
                    else
                    {
                        viewGamePublisher = new ViewGamePublisher()
                        {
                            ErrID = 1,
                            ErrText = "ViewGamePublisher cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewGamePublisher);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewGamePublisher;
        }

        private void Errors(ViewGamePublisher viewGamePublisher)
        {
            viewGamePublisher.ErrID = 1;
            viewGamePublisher.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion

    }


}
