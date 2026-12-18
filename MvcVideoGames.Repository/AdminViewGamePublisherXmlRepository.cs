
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


    public partial class AdminViewGamePublisherXmlRepository : SerializeDeserializeXmlRepository, IViewGamePublisherRepository, IViewGamePublisherXmlRepository
    {

        #region AdminViewGamePublisherXmlRepository

        private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
        private string xmlGamePublisher;
        private string xmlGamePublisherApprove;
        private string xmlGamePublisherLog;
        private string xmlUserInfoCompany;
        private string xmlUserInfoUserInfoCompanyXref;
        private string xmlUserInfoStatus;
        private string xmlGame;
        private string xmlPublisher;

        public AdminViewGamePublisherXmlRepository()
        {
            string xmlFolder = urlMapPath + "\\Xml";

            if (!Directory.Exists(xmlFolder))
                Directory.CreateDirectory(xmlFolder);

            xmlGamePublisher = xmlFolder + "\\GamePublisherXml.xml";
            if (!File.Exists(xmlGamePublisher))
            {
                File.WriteAllText(xmlGamePublisher, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GamePublisherXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><ViewGamePublisherLists></ViewGamePublisherLists></GamePublisherXml>");
            }

            xmlGamePublisherApprove = xmlFolder + "\\GamePublisherApproveXml.xml";
            if (!File.Exists(xmlGamePublisherApprove))
            {
                File.WriteAllText(xmlGamePublisherApprove, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GamePublisherApproveXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GamePublisherApproveLists></GamePublisherApproveLists></GamePublisherApproveXml>");
            }

            xmlGamePublisherLog = xmlFolder + "\\GamePublisherLogXml.xml";
            if (!File.Exists(xmlGamePublisherLog))
            {
                File.WriteAllText(xmlGamePublisherLog, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GamePublisherLogXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GamePublisherLogLists></GamePublisherLogLists></GamePublisherLogXml>");
            }

            xmlUserInfoCompany = xmlFolder + "\\UserInfoCompanyXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoCompany))
            {
                System.IO.File.WriteAllText(xmlUserInfoCompany, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoCompanyXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoCompanyLists></UserInfoCompanyLists></UserInfoCompanyXml>");
            }

            xmlUserInfoUserInfoCompanyXref = xmlFolder + "\\UserInfoUserInfoCompanyXrefXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoUserInfoCompanyXref))
            {
                System.IO.File.WriteAllText(xmlUserInfoUserInfoCompanyXref, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoUserInfoCompanyXrefXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoUserInfoCompanyXrefLists></UserInfoUserInfoCompanyXrefLists></UserInfoUserInfoCompanyXrefXml>");
            }

            xmlUserInfoStatus = xmlFolder + "\\UserInfoStatusXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoStatus))
            {
                System.IO.File.WriteAllText(xmlUserInfoStatus, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoStatusXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoStatusLists></UserInfoStatusLists></UserInfoStatusXml>");
            }

            xmlGame = xmlFolder + "\\GameXml.xml";
            if (!File.Exists(xmlGame))
            {
                File.WriteAllText(xmlGame, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GameXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GameLists></GameLists></GameXml>");
            }

            xmlPublisher = xmlFolder + "\\PublisherXml.xml";
            if (!File.Exists(xmlPublisher))
            {
                File.WriteAllText(xmlPublisher, "<?xml version=\"1.0\" encoding=\"utf-8\"?><PublisherXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><PublisherLists></PublisherLists></PublisherXml>");
            }


        }

        public IEnumerable<ViewGamePublisher> GetViewGamePublishers(int userInfoID)
        {
            List<ViewGamePublisher> viewGamePublisherLists = new List<ViewGamePublisher>();
            try
            {
                if (userInfoID != 0)
                {

                    List<UserInfoCompany> userInfoCompanyLists = new List<UserInfoCompany>();
                    List<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();
                    List<UserInfoStatus> userInfoStatusLists = new List<UserInfoStatus>();
                    List<GamePublisher> vGamePublisherLists = new List<GamePublisher>();

                    UserInfoCompanyXml userInfoCompanyXml = XmlDeserialize<UserInfoCompanyXml>(xmlUserInfoCompany);
                    userInfoCompanyLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    UserInfoUserInfoCompanyXrefXml userInfoUserInfoCompanyXrefXml = XmlDeserialize<UserInfoUserInfoCompanyXrefXml>(xmlUserInfoUserInfoCompanyXref);
                    userInfoUserInfoCompanyXrefLists = userInfoUserInfoCompanyXrefXml.UserInfoUserInfoCompanyXrefLists.ToList();

                    UserInfoStatusXml userInfoStatusXml = XmlDeserialize<UserInfoStatusXml>(xmlUserInfoStatus);
                    userInfoStatusLists = userInfoStatusXml.UserInfoStatusLists.ToList();

                    GamePublisherXml gamepublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);
                    vGamePublisherLists = gamepublisherXml.GamePublisherLists.ToList();

                    List<Game> gameLists = new List<Game>();
                    GameXml gameXml = XmlDeserialize<GameXml>(xmlGame);
                    gameLists = gameXml.GameLists;

                    List<Publisher> publisherLists = new List<Publisher>();
                    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);
                    publisherLists = publisherXml.PublisherLists;


                    var vViewGamePublisherLists =
                    (from VGamePublisher in vGamePublisherLists
                     join UUC in userInfoUserInfoCompanyXrefLists on VGamePublisher.GamePublisherUserInfoCompanyID equals UUC.UserInfoCompanyID
                     join UC in userInfoCompanyLists on UUC.UserInfoCompanyID equals UC.UserInfoCompanyID
                     join US in userInfoStatusLists on VGamePublisher.GamePublisherUserInfoStatusID equals US.UserInfoStatusID
                     join G in gameLists on VGamePublisher.GameId equals G.GameId
                     join P in publisherLists on VGamePublisher.PublisherId equals P.PublisherId
                     where UUC.UserInfoID == userInfoID
                     orderby VGamePublisher.GamePublisherId
                     select new ViewGamePublisher()
                     {
                         GamePublisherId = VGamePublisher.GamePublisherId,
                         GamePublisherUserInfoStatusID = VGamePublisher.GamePublisherUserInfoStatusID,
                         GamePublisherUserInfoCompanyID = VGamePublisher.GamePublisherUserInfoCompanyID,
                         GameId = VGamePublisher.GameId,
                         PublisherId = VGamePublisher.PublisherId,
                         GamePublisherActiveYesNo = VGamePublisher.GamePublisherActiveYesNo,

                         UserInfoStatusName = US.UserInfoStatusName,
                         UserInfoCompanyName = UC.UserInfoCompanyName,
                         Game_name = G.Game_name,
                         Publisher_name = P.Publisher_name

                     });

                    viewGamePublisherLists = vViewGamePublisherLists.ToList();

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewGamePublisherLists;
        }

        public IEnumerable<GamePublisherApprove> GetViewGamePublisherApprovesById(int gamePublisherId)
        {

            List<GamePublisherApprove> gamepublisherApproveLists = new List<GamePublisherApprove>();

            try
            {
                if (gamePublisherId != 0)
                {

                    GamePublisherApproveXml gamepublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);
                    gamepublisherApproveLists = gamepublisherApproveXml.GamePublisherApproveLists.Where(a => a.GamePublisherId == gamePublisherId).ToList();
                    gamepublisherApproveLists.Sort((u1, u2) => u1.GamePublisherApproveID.CompareTo(u2.GamePublisherApproveID));

                    int x = 0;
                    foreach (var gamepublisherApprove in gamepublisherApproveLists)
                    {
                        gamepublisherApprove.GamePublisherApproveID = ++x;
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return gamepublisherApproveLists;

        }

        public IEnumerable<GamePublisherLog> GetViewGamePublisherLogsById(int gamePublisherId)
        {

            List<GamePublisherLog> gamepublisherLogLists = new List<GamePublisherLog>();

            try
            {
                if (gamePublisherId != 0)
                {


                    GamePublisherLogXml gamepublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);
                    gamepublisherLogLists = gamepublisherLogXml.GamePublisherLogLists.Where(a => a.GamePublisherId == gamePublisherId).ToList();
                    gamepublisherLogLists.Sort((u1, u2) => u1.GamePublisherLogID.CompareTo(u2.GamePublisherLogID));

                    int y = 0;
                    foreach (var gamepublisherLog in gamepublisherLogLists)
                    {
                        gamepublisherLog.GamePublisherLogID = ++y;
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return gamepublisherLogLists;

        }

        public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
        {
            IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefList = new List<UserInfoUserInfoCompanyXref>();

            if (userInfoID != 0)
            {
                LoadUserInfoXmlStringRepository loadUserInfoXmlStringRepository = new LoadUserInfoXmlStringRepository();
                userInfoUserInfoCompanyXrefList = loadUserInfoXmlStringRepository.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
            }

            return userInfoUserInfoCompanyXrefList;

        }


        public ViewGamePublisher GetViewGamePublisherById(int gamePublisherId)
        {
            ViewGamePublisher viewGamePublisher = new ViewGamePublisher();

            try
            {
                if (gamePublisherId != 0)
                {

                    List<UserInfoCompany> userInfoCompanyLists = new List<UserInfoCompany>();
                    List<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();
                    List<UserInfoStatus> userInfoStatusLists = new List<UserInfoStatus>();
                    List<GamePublisher> vGamePublisherLists = new List<GamePublisher>();

                    UserInfoCompanyXml userInfoCompanyXml = XmlDeserialize<UserInfoCompanyXml>(xmlUserInfoCompany);
                    userInfoCompanyLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    UserInfoUserInfoCompanyXrefXml userInfoUserInfoCompanyXrefXml = XmlDeserialize<UserInfoUserInfoCompanyXrefXml>(xmlUserInfoUserInfoCompanyXref);
                    userInfoUserInfoCompanyXrefLists = userInfoUserInfoCompanyXrefXml.UserInfoUserInfoCompanyXrefLists.ToList();

                    UserInfoStatusXml userInfoStatusXml = XmlDeserialize<UserInfoStatusXml>(xmlUserInfoStatus);
                    userInfoStatusLists = userInfoStatusXml.UserInfoStatusLists.ToList();

                    GamePublisherXml gamepublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);
                    vGamePublisherLists = gamepublisherXml.GamePublisherLists.ToList();

                    List<Game> gameLists = new List<Game>();
                    GameXml gameXml = XmlDeserialize<GameXml>(xmlGame);
                    gameLists = gameXml.GameLists;

                    List<Publisher> publisherLists = new List<Publisher>();
                    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);
                    publisherLists = publisherXml.PublisherLists;


                    var vViewGamePublisherLists =
                    (from VGamePublisher in vGamePublisherLists
                     join UUC in userInfoUserInfoCompanyXrefLists on VGamePublisher.GamePublisherUserInfoCompanyID equals UUC.UserInfoCompanyID
                     join UC in userInfoCompanyLists on UUC.UserInfoCompanyID equals UC.UserInfoCompanyID
                     join US in userInfoStatusLists on VGamePublisher.GamePublisherUserInfoStatusID equals US.UserInfoStatusID
                     join G in gameLists on VGamePublisher.GameId equals G.GameId
                     join P in publisherLists on VGamePublisher.PublisherId equals P.PublisherId
                     where VGamePublisher.GamePublisherId == gamePublisherId
                     select new ViewGamePublisher()
                     {
                         GamePublisherId = VGamePublisher.GamePublisherId,
                         GamePublisherUserInfoStatusID = VGamePublisher.GamePublisherUserInfoStatusID,
                         GamePublisherUserInfoCompanyID = VGamePublisher.GamePublisherUserInfoCompanyID,
                         GameId = VGamePublisher.GameId,
                         PublisherId = VGamePublisher.PublisherId,
                         GamePublisherActiveYesNo = VGamePublisher.GamePublisherActiveYesNo,

                         UserInfoStatusName = US.UserInfoStatusName,
                         UserInfoCompanyName = UC.UserInfoCompanyName,
                         Game_name = G.Game_name,
                         Publisher_name = P.Publisher_name

                     });

                    viewGamePublisher = vViewGamePublisherLists.FirstOrDefault();

                }
                else
                {
                    viewGamePublisher.ErrID = 1;
                    viewGamePublisher.ErrText = "gamePublisherId cannot be zero.";
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewGamePublisher);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewGamePublisher;
        }

        public ViewGamePublisher InsertViewGamePublisher(ViewGamePublisher viewGamePublisher)
        {

            try
            {
                if (viewGamePublisher != null)
                {
                    if (viewGamePublisher.GamePublisherId != 0)
                    {

                        GamePublisherXml gamepublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

                        if (gamepublisherXml.GamePublisherLists == null)
                        {
                            gamepublisherXml.GamePublisherLists = new List<GamePublisher>();
                        }
                        gamepublisherXml.GamePublisherLists.Sort((u1, u2) => u1.GamePublisherId.CompareTo(u2.GamePublisherId));

                        viewGamePublisher.GamePublisherId = gamepublisherXml.GamePublisherLists.Count == 0 ? 1 : gamepublisherXml.GamePublisherLists.Max(x => x.GamePublisherId) + 1;

                        GamePublisher gamepublisher = new GamePublisher()
                        {
                            GamePublisherId = viewGamePublisher.GamePublisherId,
                            GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID,
                            GamePublisherUserInfoCompanyID = viewGamePublisher.GamePublisherUserInfoCompanyID,
                            GameId = viewGamePublisher.GameId,
                            PublisherId = viewGamePublisher.PublisherId,
                            GamePublisherActiveYesNo = viewGamePublisher.GamePublisherActiveYesNo,

                        };

                        gamepublisherXml.GamePublisherLists.Add(gamepublisher);
                        XmlSerialize(gamepublisherXml, xmlGamePublisher);

                        InsertViewGamePublisherLogXml(viewGamePublisher.GamePublisherId, "Created");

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
                XmlErrors(viewGamePublisher);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewGamePublisher;
        }

        public ViewGamePublisher UpdateViewGamePublisher(ViewGamePublisher viewGamePublisher)
        {

            try
            {
                if (viewGamePublisher != null)
                {

                    if (viewGamePublisher.GamePublisherId != 0)
                    {

                        GamePublisherXml gamepublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

                        if (gamepublisherXml.GamePublisherLists == null)
                        {
                            gamepublisherXml.GamePublisherLists = new List<GamePublisher>();
                        }

                        foreach (var gamepublisher in gamepublisherXml.GamePublisherLists)
                        {
                            if (gamepublisher.GamePublisherId == viewGamePublisher.GamePublisherId)
                            {
                                gamepublisher.GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID;
                                gamepublisher.GamePublisherUserInfoCompanyID = viewGamePublisher.GamePublisherUserInfoCompanyID;
                                gamepublisher.GameId = viewGamePublisher.GameId;
                                gamepublisher.PublisherId = viewGamePublisher.PublisherId;
                                gamepublisher.GamePublisherActiveYesNo = viewGamePublisher.GamePublisherActiveYesNo;

                                gamepublisher.UpdateUserName = viewGamePublisher.UpdateUserName;
                                gamepublisher.UpdateFullName = viewGamePublisher.UpdateFullName;
                                gamepublisher.UpdateDate = viewGamePublisher.UpdateDate;

                                XmlSerialize(gamepublisherXml, xmlGamePublisher);
                                InsertViewGamePublisherLogXml(viewGamePublisher.GamePublisherId, Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Created));
                                break;
                            }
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
                XmlErrors(viewGamePublisher);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewGamePublisher;
        }

        public ViewGamePublisher SignedUnsignedUpdateViewGamePublisher(ViewGamePublisher viewGamePublisher)
        {

            try
            {
                if (viewGamePublisher != null)
                {
                    if (viewGamePublisher.GamePublisherId != 0)
                    {

                        GamePublisherXml gamepublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

                        if (gamepublisherXml.GamePublisherLists == null)
                        {
                            gamepublisherXml.GamePublisherLists = new List<GamePublisher>();
                        }

                        foreach (var gamepublisher in gamepublisherXml.GamePublisherLists)
                        {
                            if (gamepublisher.GamePublisherId == viewGamePublisher.GamePublisherId)
                            {

                                string noteMessage = Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Signed);

                                noteMessage = viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Unsigned ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Unsigned) : noteMessage;

                                if (viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Unsigned)
                                {
                                    viewGamePublisher.GamePublisherUserInfoStatusID = (int)EnumUserInfoStatus.Created;
                                }

                                gamepublisher.GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID;
                                gamepublisher.GamePublisherUserInfoCompanyID = viewGamePublisher.GamePublisherUserInfoCompanyID;
                                gamepublisher.GameId = viewGamePublisher.GameId;
                                gamepublisher.PublisherId = viewGamePublisher.PublisherId;
                                gamepublisher.GamePublisherActiveYesNo = viewGamePublisher.GamePublisherActiveYesNo;

                                gamepublisher.UpdateUserName = viewGamePublisher.UpdateUserName;
                                gamepublisher.UpdateFullName = viewGamePublisher.UpdateFullName;
                                gamepublisher.UpdateDate = viewGamePublisher.UpdateDate;

                                XmlSerialize(gamepublisherXml, xmlGamePublisher);
                                InsertViewGamePublisherLogXml(viewGamePublisher.GamePublisherId, noteMessage);

                                viewGamePublisher.NoteMessage = noteMessage;
                                break;
                            }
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
                XmlErrors(viewGamePublisher);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewGamePublisher;
        }

        public ViewGamePublisher ApproveCompeteRejectRevokeViewGamePublisher(ViewGamePublisher viewGamePublisher, string noteMessage)
        {

            try
            {
                if (viewGamePublisher != null)
                {
                    if (viewGamePublisher.GamePublisherId != 0)
                    {

                        GamePublisherXml gamepublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

                        if (gamepublisherXml.GamePublisherLists == null)
                        {
                            gamepublisherXml.GamePublisherLists = new List<GamePublisher>();
                        }

                        foreach (var gamepublisher in gamepublisherXml.GamePublisherLists)
                        {
                            if (gamepublisher.GamePublisherId == viewGamePublisher.GamePublisherId)
                            {

                                if (viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Approved || viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Complete || viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Rejected || viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Revoked)
                                {
                                    string memoMessage = Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Approved);

                                    memoMessage = viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Rejected ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Rejected) : viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Complete ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Complete) : viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Revoked ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Revoked) : memoMessage;

                                    if (!string.IsNullOrWhiteSpace(noteMessage))
                                    {
                                        memoMessage = memoMessage + " - " + noteMessage;
                                    }

                                    if (viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Approved || viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Complete || viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Revoked)
                                    {
                                        gamepublisher.GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID;
                                        gamepublisher.UpdateUserName = viewGamePublisher.UpdateUserName;
                                        gamepublisher.UpdateFullName = viewGamePublisher.UpdateFullName;
                                        gamepublisher.UpdateDate = viewGamePublisher.UpdateDate;
                                        XmlSerialize(gamepublisherXml, xmlGamePublisher);
                                        InsertViewGamePublisherApprove(viewGamePublisher.GamePublisherId);
                                    }
                                    else if (viewGamePublisher.GamePublisherUserInfoStatusID == (int)EnumUserInfoStatus.Rejected)
                                    {
                                        gamepublisher.GamePublisherUserInfoStatusID = (int)EnumUserInfoStatus.Created;
                                        gamepublisher.UpdateUserName = viewGamePublisher.UpdateUserName;
                                        gamepublisher.UpdateFullName = viewGamePublisher.UpdateFullName;
                                        gamepublisher.UpdateDate = viewGamePublisher.UpdateDate;
                                        XmlSerialize(gamepublisherXml, xmlGamePublisher);
                                        DeleteViewGamePublisherApprove(viewGamePublisher.GamePublisherId);
                                    }

                                    InsertViewGamePublisherLogXml(viewGamePublisher.GamePublisherId, memoMessage);
                                    viewGamePublisher.NoteMessage = memoMessage;
                                    break;
                                }

                            }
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
                XmlErrors(viewGamePublisher);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewGamePublisher;

        }


        public ViewGamePublisher DeleteViewGamePublisher(int gamePublisherId, ViewGamePublisher viewGamePublisher)
        {

            try
            {
                if (viewGamePublisher != null)
                {
                    if (gamePublisherId != 0)
                    {

                        GamePublisherApproveXml gamepublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);
                        if (gamepublisherApproveXml.GamePublisherApproveLists == null)
                        {
                            gamepublisherApproveXml.GamePublisherApproveLists = new List<GamePublisherApprove>();
                        }

                        GamePublisherLogXml gamepublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);
                        if (gamepublisherLogXml.GamePublisherLogLists == null)
                        {
                            gamepublisherLogXml.GamePublisherLogLists = new List<GamePublisherLog>();
                        }

                        GamePublisherXml gamepublisherXml = XmlDeserialize<GamePublisherXml>(xmlGamePublisher);

                        if (gamepublisherXml.GamePublisherLists == null)
                        {
                            gamepublisherXml.GamePublisherLists = new List<GamePublisher>();
                        }

                        gamepublisherApproveXml.GamePublisherApproveLists.RemoveAll(x => x.GamePublisherId == gamePublisherId);
                        XmlSerialize(gamepublisherApproveXml, xmlGamePublisherApprove);

                        gamepublisherLogXml.GamePublisherLogLists.RemoveAll(x => x.GamePublisherId == gamePublisherId);
                        XmlSerialize(gamepublisherLogXml, xmlGamePublisherLog);


                        gamepublisherXml.GamePublisherLists.RemoveAll(x => x.GamePublisherId == gamePublisherId);
                        XmlSerialize(gamepublisherXml, xmlGamePublisher);

                        viewGamePublisher.DeleteTrueFalse = true;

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
                XmlErrors(viewGamePublisher);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewGamePublisher;
        }

        public GamePublisherApprove InsertViewGamePublisherApprove(int gamePublisherId)
        {

            GamePublisherApprove gamepublisherApprove = new GamePublisherApprove();

            try
            {
                if (gamePublisherId != 0)
                {

                    GamePublisherApproveXml gamepublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);

                    if (gamepublisherApproveXml.GamePublisherApproveLists == null)
                    {
                        gamepublisherApproveXml.GamePublisherApproveLists = new List<GamePublisherApprove>();
                    }

                    gamepublisherApproveXml.GamePublisherApproveLists.Sort((u1, u2) => u1.GamePublisherId.CompareTo(u2.GamePublisherId));

                    List<GamePublisherApprove> gamepublisherApproveLists = gamepublisherApproveXml.GamePublisherApproveLists.Where(a => a.UserInfoID == gamepublisherApprove._UserInfoID).ToList();
                    if (gamepublisherApproveLists.Count == 0)
                    {

                        gamepublisherApprove.GamePublisherApproveID = gamepublisherApproveXml.GamePublisherApproveLists.Count == 0 ? 1 : gamepublisherApproveXml.GamePublisherApproveLists.Max(x => x.GamePublisherApproveID) + 1;
                        gamepublisherApprove.GamePublisherId = gamePublisherId;
                        gamepublisherApprove.UserInfoID = gamepublisherApprove._UserInfoID;
                        gamepublisherApprove.UserInfoJobTitle = gamepublisherApprove._UserInfoJobTitle;
                        gamepublisherApproveXml.GamePublisherApproveLists.Add(gamepublisherApprove);
                        XmlSerialize(gamepublisherApproveXml, xmlGamePublisherApprove);
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return gamepublisherApprove;
        }

        public GamePublisherApprove DeleteViewGamePublisherApprove(int gamePublisherId)
        {

            GamePublisherApprove gamepublisherApprove = new GamePublisherApprove();
            try
            {

                if (gamePublisherId != 0)
                {

                    GamePublisherApproveXml gamepublisherApproveXml = XmlDeserialize<GamePublisherApproveXml>(xmlGamePublisherApprove);

                    if (gamepublisherApproveXml.GamePublisherApproveLists == null)
                    {
                        gamepublisherApproveXml.GamePublisherApproveLists = new List<GamePublisherApprove>();
                    }

                    gamepublisherApproveXml.GamePublisherApproveLists.RemoveAll(x => x.GamePublisherId == gamePublisherId);
                    XmlSerialize(gamepublisherApproveXml, xmlGamePublisherApprove);

                    gamepublisherApprove.DeleteTrueFalse = true;

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return gamepublisherApprove;
        }

        public GamePublisherLog InsertViewGamePublisherLogXml(int gamePublisherId, string memoMessage)
        {

            GamePublisherLog gamepublisherLog = new GamePublisherLog();

            try
            {
                if (gamePublisherId != 0)
                {


                    GamePublisherLogXml gamepublisherLogXml = XmlDeserialize<GamePublisherLogXml>(xmlGamePublisherLog);

                    if (gamepublisherLogXml.GamePublisherLogLists == null)
                    {
                        gamepublisherLogXml.GamePublisherLogLists = new List<GamePublisherLog>();
                    }

                    gamepublisherLogXml.GamePublisherLogLists.Sort((u1, u2) => u1.GamePublisherId.CompareTo(u2.GamePublisherId));
                    gamepublisherLog.GamePublisherLogID = gamepublisherLogXml.GamePublisherLogLists.Count == 0 ? 1 : gamepublisherLogXml.GamePublisherLogLists.Max(x => x.GamePublisherLogID) + 1;
                    gamepublisherLog.GamePublisherId = gamePublisherId;
                    gamepublisherLog.LogMessage = memoMessage;

                    gamepublisherLogXml.GamePublisherLogLists.Add(gamepublisherLog);
                    XmlSerialize(gamepublisherLogXml, xmlGamePublisherLog);

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return gamepublisherLog;
        }


        private void XmlErrors(ViewGamePublisher viewGamePublisher)
        {
            viewGamePublisher.ErrID = 1;
            viewGamePublisher.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion


    }


}
