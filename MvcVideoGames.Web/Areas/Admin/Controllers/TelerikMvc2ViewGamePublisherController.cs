
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Web.UI.WebControls;
using MvcVideoGames.Web.Areas.Admin.Models;
using MvcVideoGames.BL;
using MvcVideoGames.Models;
using MvcVideoGames.Models.Interface;
using MvcVideoGames.Repository;

namespace MvcVideoGames.Web.Areas.Admin.Controllers
{

    public class TelerikMvc2ViewGamePublisherController : AdminBaseObjectController
    {
        // GET: ViewGamePublisher
        private IViewGamePublisherBL bl;


        public TelerikMvc2ViewGamePublisherController()
        {
            bl = new AdminViewGamePublisherBL(new AdminViewGamePublisherXmlRepository());
        }

        private void BindUserInfo(int id)
        {
            try
            {
                if (id != 0)
                {
                    IEnumerable<GamePublisherApprove> viewGamePublisherApprovesLists = bl.GetViewGamePublisherApprovesById(id);
                    ViewData["viewGamePublisherApprovesLists"] = viewGamePublisherApprovesLists;

                    IEnumerable<GamePublisherLog> viewGamePublisherLogsLists = bl.GetViewGamePublisherLogsById(id);
                    ViewData["viewGamePublisherLogsLists"] = viewGamePublisherLogsLists;
                }
                else
                {
                    DisplayAlert("id cannot be zero.");
                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.Ex(exception);
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");

            }
        }

        private void BindUserInfo2()
        {
            try
            {
                int userInfoID = SessionBool() ? (int)Session[SessionName() + "UserInfoID"] : 0;
                IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = bl.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
                ViewData["userInfoUserInfoCompanyXrefLists"] = userInfoUserInfoCompanyXrefLists;

                IGameBL blGame = new AdminGameBL(new AdminGameXmlRepository());
                IEnumerable<Game> gameLists = blGame.GetGames();
                ViewData["gameLists"] = gameLists;

                IPublisherBL blPublisher = new AdminPublisherBL(new AdminPublisherXmlRepository());
                IEnumerable<Publisher> publisherLists = blPublisher.GetPublishers();
                ViewData["publisherLists"] = publisherLists;

            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.Ex(exception);
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");

            }
        }

        public ActionResult Index()
        {
            List<ViewGamePublisherViewModel> viewGamePublisherViewModels = new List<ViewGamePublisherViewModel>();
            int userInfoID = SessionBool() ? (int)Session[SessionName() + "UserInfoID"] : 0;
            IEnumerable<ViewGamePublisher> viewGamePublishers = bl.GetViewGamePublishers(userInfoID);
            foreach (var viewGamePublisher in viewGamePublishers)
            {
                viewGamePublisherViewModels.Add(new ViewGamePublisherViewModel()
                {
                    GamePublisherId = viewGamePublisher.GamePublisherId,
                    GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID,
                    GamePublisherUserInfoCompanyID = viewGamePublisher.GamePublisherUserInfoCompanyID,
                    GameId = viewGamePublisher.GameId,
                    PublisherId = viewGamePublisher.PublisherId,
                    GamePublisherActiveYesNo = viewGamePublisher.GamePublisherActiveYesNo,
                    UserInfoCompanyName = viewGamePublisher.UserInfoCompanyName,
                    UserInfoStatusName = viewGamePublisher.UserInfoStatusName,
                    Game_name = viewGamePublisher.Game_name,
                    Publisher_name = viewGamePublisher.Publisher_name

                });
            }

            return View(viewGamePublisherViewModels);
        }

        // GET: ViewGamePublisher/Details
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            ViewGamePublisher viewGamePublisher = bl.GetViewGamePublisherById((int)id);
            if (viewGamePublisher == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            ViewGamePublisherViewModel viewGamePublisherViewModel = new ViewGamePublisherViewModel()
            {
                GamePublisherId = viewGamePublisher.GamePublisherId,
                GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID,
                GamePublisherUserInfoCompanyID = viewGamePublisher.GamePublisherUserInfoCompanyID,
                GameId = viewGamePublisher.GameId,
                PublisherId = viewGamePublisher.PublisherId,
                GamePublisherActiveYesNo = viewGamePublisher.GamePublisherActiveYesNo,
                UserInfoCompanyName = viewGamePublisher.UserInfoCompanyName,
                UserInfoStatusName = viewGamePublisher.UserInfoStatusName,
                Game_name = viewGamePublisher.Game_name,
                Publisher_name = viewGamePublisher.Publisher_name

            };
            BindUserInfo((int)id);
            return View(viewGamePublisherViewModel);

        }


        // GET: ViewGamePublisher/Create
        public ActionResult Create()
        {
            ViewGamePublisherViewModel viewGamePublisherViewModel = new ViewGamePublisherViewModel()
            {
                GamePublisherId = 1,
                GamePublisherUserInfoStatusID = (int)EnumUserInfoStatus.Created,
                GamePublisherUserInfoCompanyID = 1,
                UserInfoStatusName = "Not Created",
                GameId = 1,
                PublisherId = 1
            };
            BindUserInfo2();
            return View(viewGamePublisherViewModel);
        }

        // POST: ViewGamePublisher/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ViewGamePublisherViewModel viewGamePublisherViewModel)
        {
            try
            {

                if (viewGamePublisherViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoCompanyID;
                bool successUserInfoCompanyID = int.TryParse(viewGamePublisherViewModel.UserInfoCompanyIDString, out userInfoCompanyID);
                if (!successUserInfoCompanyID)
                {
                    userInfoCompanyID = 0;
                }
                viewGamePublisherViewModel.GamePublisherUserInfoCompanyID = userInfoCompanyID;

                int gameId;
                bool successGameId = int.TryParse(viewGamePublisherViewModel.GameIdString, out gameId);
                if (!successGameId)
                {
                    gameId = 0;
                }
                viewGamePublisherViewModel.GameId = gameId;

                int publisherId;
                bool successPublisherId = int.TryParse(viewGamePublisherViewModel.PublisherIdString, out publisherId);
                if (!successPublisherId)
                {
                    publisherId = 0;
                }
                viewGamePublisherViewModel.PublisherId = publisherId;


                if (ModelState.IsValid)
                {

                    ViewGamePublisher viewGamePublisher = new ViewGamePublisher()
                    {
                        GamePublisherId = viewGamePublisherViewModel.GamePublisherId,
                        GamePublisherUserInfoStatusID = viewGamePublisherViewModel.GamePublisherUserInfoStatusID,
                        GamePublisherUserInfoCompanyID = viewGamePublisherViewModel.GamePublisherUserInfoCompanyID,
                        GameId = viewGamePublisherViewModel.GameId,
                        PublisherId = viewGamePublisherViewModel.PublisherId,
                        GamePublisherActiveYesNo = viewGamePublisherViewModel.GamePublisherActiveYesNo
                    };

                    if (bl.InsertViewGamePublisher(viewGamePublisher))
                    {
                        if (viewGamePublisher.ErrID == 0)
                        {
                            return RedirectToAction("Edit", "TelerikMvc2ViewGamePublisher", new { id = viewGamePublisher.GamePublisherId, area = "Admin" });
                        }
                        else
                        {
                            DisplayAlert(viewGamePublisher.ErrText);
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(viewGamePublisher));
                    }
                }

                BindUserInfo2();

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return View(viewGamePublisherViewModel);
        }


        // GET: ViewGamePublisher/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            ViewGamePublisher viewGamePublisher = bl.GetViewGamePublisherById((int)id);
            if (viewGamePublisher == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            ViewGamePublisherViewModel viewGamePublisherViewModel = new ViewGamePublisherViewModel()
            {
                GamePublisherId = viewGamePublisher.GamePublisherId,
                GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID,
                GamePublisherUserInfoCompanyID = viewGamePublisher.GamePublisherUserInfoCompanyID,
                GameId = viewGamePublisher.GameId,
                PublisherId = viewGamePublisher.PublisherId,
                GamePublisherActiveYesNo = viewGamePublisher.GamePublisherActiveYesNo,
                UserInfoCompanyName = viewGamePublisher.UserInfoCompanyName,
                UserInfoStatusName = viewGamePublisher.UserInfoStatusName,

                UserInfoCompanyIDString = viewGamePublisher.GamePublisherUserInfoCompanyID.ToString(),
                GameIdString = viewGamePublisher.GameId.ToString(),
                PublisherIdString = viewGamePublisher.PublisherId.ToString(),
                Game_name = viewGamePublisher.Game_name,
                Publisher_name = viewGamePublisher.Publisher_name

            };

            ButtonEditApprovedYesNo((int)id, viewGamePublisherViewModel.GamePublisherUserInfoStatusID);
            BindUserInfo((int)id);
            BindUserInfo2();

            return View(viewGamePublisherViewModel);

        }

        // POST: ViewGamePublisher/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, string buttonForm, ViewGamePublisherViewModel viewGamePublisherViewModel)
        {
            try
            {

                if (!id.HasValue)
                {
                    return RedirectToAction("BadRequest", "Error", new { area = "" });
                }

                if (viewGamePublisherViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoCompanyID;
                bool successUserInfoCompanyID = int.TryParse(viewGamePublisherViewModel.UserInfoCompanyIDString, out userInfoCompanyID);
                if (!successUserInfoCompanyID)
                {
                    userInfoCompanyID = 0;
                }
                viewGamePublisherViewModel.GamePublisherUserInfoCompanyID = userInfoCompanyID;

                int gameId;
                bool successGameId = int.TryParse(viewGamePublisherViewModel.GameIdString, out gameId);
                if (!successGameId)
                {
                    gameId = 0;
                }
                viewGamePublisherViewModel.GameId = gameId;

                int publisherId;
                bool successPublisherId = int.TryParse(viewGamePublisherViewModel.PublisherIdString, out publisherId);
                if (!successPublisherId)
                {
                    publisherId = 0;
                }
                viewGamePublisherViewModel.PublisherId = publisherId;


                if (ModelState.IsValid)
                {

                    if (buttonForm == "E" || buttonForm == "S")
                    {

                        ViewGamePublisher viewGamePublisher = new ViewGamePublisher()
                        {
                            GamePublisherId = viewGamePublisherViewModel.GamePublisherId,
                            GamePublisherUserInfoStatusID = viewGamePublisherViewModel.GamePublisherUserInfoStatusID,
                            GamePublisherUserInfoCompanyID = viewGamePublisherViewModel.GamePublisherUserInfoCompanyID,
                            GameId = viewGamePublisherViewModel.GameId,
                            PublisherId = viewGamePublisherViewModel.PublisherId,
                            GamePublisherActiveYesNo = viewGamePublisherViewModel.GamePublisherActiveYesNo
                        };

                        if (buttonForm == "E")
                        {

                            if (bl.UpdateViewGamePublisher(viewGamePublisher))
                            {
                                if (viewGamePublisher.ErrID != 0)
                                {
                                    DisplayAlert(viewGamePublisher.ErrText);
                                }
                                else
                                {
                                    return RedirectToAction("Edit", "TelerikMvc2ViewGamePublisher", new { id = viewGamePublisher.GamePublisherId, area = "Admin" });
                                }
                            }
                            else
                            {
                                DisplayAlert(MsgText(viewGamePublisher));
                            }
                        }
                        else if (buttonForm == "S")
                        {
                            viewGamePublisher.GamePublisherUserInfoStatusID = (int)EnumUserInfoStatus.Signed;
                            if (bl.SignedUnsignedUpdateViewGamePublisher(viewGamePublisher))
                            {
                                if (viewGamePublisher.ErrID != 0)
                                {
                                    DisplayAlert(viewGamePublisher.ErrText);
                                }
                                else
                                {
                                    MailMessage(viewGamePublisher);
                                    return RedirectToAction("Edit", "TelerikMvc2ViewGamePublisher", new { id = viewGamePublisher.GamePublisherId, area = "Admin" });
                                }

                            }
                            else
                            {
                                DisplayAlert(MsgText(viewGamePublisher));
                            }
                        }
                    }

                }
                else if (buttonForm == "U")
                {

                    ViewGamePublisher viewGamePublisher = bl.GetViewGamePublisherById((int)id);

                    viewGamePublisher.GamePublisherUserInfoStatusID = (int)EnumUserInfoStatus.Unsigned;

                    if (bl.SignedUnsignedUpdateViewGamePublisher(viewGamePublisher))
                    {
                        if (viewGamePublisher.ErrID != 0)
                        {
                            DisplayAlert(viewGamePublisher.ErrText);
                        }
                        else
                        {
                            MailMessage(viewGamePublisher);
                            return RedirectToAction("Edit", "TelerikMvc2ViewGamePublisher", new { id = viewGamePublisher.GamePublisherId, area = "Admin" });
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(viewGamePublisher));
                    }

                }

                ButtonEditApprovedYesNo((int)id, viewGamePublisherViewModel.GamePublisherUserInfoStatusID);
                BindUserInfo((int)id);
                BindUserInfo2();

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return View(viewGamePublisherViewModel);
        }

        public ActionResult UserInfoStatusACRR(int? id)
        {

            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            IList<ListItem> approveCompeteRejectRevokeLists = new List<ListItem>();
            foreach (int us in Enum.GetValues(typeof(EnumUserInfoStatusACRR)))
            {
                ListItem item = new ListItem(Enum.GetName(typeof(EnumUserInfoStatusACRR), us), us.ToString());
                approveCompeteRejectRevokeLists.Add(item);
            }
            ViewData["approveCompeteRejectRevokeLists"] = approveCompeteRejectRevokeLists;

            UserInfoStatusACRRViewModel model = new UserInfoStatusACRRViewModel();
            model.UserInfoStatusACRRID = (int)id;
            return PartialView(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit_ApproveCompeteRejectRevoke(UserInfoStatusACRRViewModel model)
        {
            try
            {

                if (model == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                ViewGamePublisher viewGamePublisher = bl.GetViewGamePublisherById(model.UserInfoStatusACRRID);

                if (viewGamePublisher == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }


                viewGamePublisher.GamePublisherUserInfoStatusID = (int)model.UserInfoStatusACRREnum;

                if (bl.ApproveCompeteRejectRevokeViewGamePublisher(viewGamePublisher, model.NoteMessage))
                {
                    if (viewGamePublisher.ErrID != 0)
                    {
                        DisplayAlert(viewGamePublisher.ErrText);
                    }
                    else
                    {
                        MailMessage(viewGamePublisher);
                        return RedirectToAction("Edit", "TelerikMvc2ViewGamePublisher", new { id = model.UserInfoStatusACRRID, area = "Admin" });
                    }
                }
                else
                {
                    DisplayAlert(MsgText(viewGamePublisher));
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return null;
        }


        // POST: ViewGamePublisher/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            string msg = string.Empty;

            try
            {
                if (id != 0)
                {
                    ViewGamePublisher viewGamePublisher = bl.GetViewGamePublisherById(id);
                    if (viewGamePublisher != null)
                    {

                        if (bl.DeleteViewGamePublisher(id, viewGamePublisher))
                        {
                            if (viewGamePublisher.ErrID != 0)
                            {
                                msg = viewGamePublisher.ErrText;
                            }
                            else
                            {
                                return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            msg = "GamePublisherId cannot be zero.";
                        }
                    }
                    else
                    {
                        msg = "ViewGamePublisher is null.";
                    }

                }
                else
                {
                    msg = "id cannot be zero.";
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
        }

        public string MsgText(ViewGamePublisher viewGamePublisher)
        {
            string msg = string.Empty;

            if (viewGamePublisher != null)
            {

                Dictionary<string, string>
                isVal = bl.ViewGamePublisherIsValid(viewGamePublisher);


                foreach (var kvp in isVal)
                    msg += "*\t" + kvp.Value + "\n";

            }
            else
            {
                msg = "ViewGamePublisher cannot be null.";
            }

            return msg;
        }

        public void MailMessage(ViewGamePublisher viewGamePublisher)
        {
            if (viewGamePublisher != null)
            {
                MailMessageObject mail = new MailMessageObject();
                mail.MailMessage(viewGamePublisher.GamePublisherId, viewGamePublisher.GamePublisherUserInfoCompanyID, viewGamePublisher.NoteMessage);
            }
            else
            {
                DisplayAlert("ViewGamePublisher cannot be null.");
            }

        }
    }

}
