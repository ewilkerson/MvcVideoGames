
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

    public class LoadUserInfoController : AdminBaseObjectController
    {
        // GET: LoadUserInfo
        private ILoadUserInfoBL bl;

        public LoadUserInfoController()
        {
            bl = new AdminLoadUserInfoBL(new AdminLoadUserInfoXmlRepository());
        }

        private void BindUserInfo()
        {
            try
            {
                IUserInfoAccessLevelBL blUserInfoAccessLevel = new AdminUserInfoAccessLevelBL(new AdminUserInfoAccessLevelXmlRepository());
                IEnumerable<UserInfoAccessLevel> userInfoAccessLevelLists = blUserInfoAccessLevel.GetUserInfoAccessLevels();
                ViewData["userInfoAccessLevelLists"] = userInfoAccessLevelLists;
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.Ex(exception);
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");

            }
        }

        public ActionResult Index()
        {
            List<LoadUserInfoViewModel> loadUserInfoViewModels = new List<LoadUserInfoViewModel>();
            IEnumerable<LoadUserInfo> loadUserInfos = bl.GetLoadUserInfos();
            foreach (var loadUserInfo in loadUserInfos)
            {
                loadUserInfoViewModels.Add(new LoadUserInfoViewModel()
                {
                    UserInfoID = loadUserInfo.UserInfoID,
                    UserInfoUserIdentityName = loadUserInfo.UserInfoUserIdentityName,
                    UserInfoUserName = loadUserInfo.UserInfoUserName,
                    UserInfoFullName = loadUserInfo.UserInfoFullName,
                    UserInfoEmailAddress = loadUserInfo.UserInfoEmailAddress,
                    UserInfoJobTitle = loadUserInfo.UserInfoJobTitle,
                    UserInfoActiveYesNo = loadUserInfo.UserInfoActiveYesNo,
                    UserInfoAccessLevelID = loadUserInfo.UserInfoAccessLevelID,
                    UserInfoAccessLevelName = loadUserInfo.UserInfoAccessLevelName
                });
            }


            return View(loadUserInfoViewModels);
        }

        // GET: LoadUserInfo/Details
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            LoadUserInfo loadUserInfo = bl.GetLoadUserInfoById((int)id);
            if (loadUserInfo == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            LoadUserInfoViewModel loadUserInfoViewModel = new LoadUserInfoViewModel()
            {
                UserInfoID = loadUserInfo.UserInfoID,
                UserInfoUserIdentityName = loadUserInfo.UserInfoUserIdentityName,
                UserInfoUserName = loadUserInfo.UserInfoUserName,
                UserInfoFullName = loadUserInfo.UserInfoFullName,
                UserInfoEmailAddress = loadUserInfo.UserInfoEmailAddress,
                UserInfoJobTitle = loadUserInfo.UserInfoJobTitle,
                UserInfoActiveYesNo = loadUserInfo.UserInfoActiveYesNo,
                UserInfoAccessLevelID = loadUserInfo.UserInfoAccessLevelID,
                UserInfoAccessLevelName = loadUserInfo.UserInfoAccessLevelName
            };

            return View(loadUserInfoViewModel);

        }


        // GET: LoadUserInfo/Create
        public ActionResult Create()
        {
            LoadUserInfoViewModel loadUserInfoViewModel = new LoadUserInfoViewModel()
            {
                UserInfoAccessLevelID = 1
            };

            BindUserInfo();
            return View(loadUserInfoViewModel);
        }

        // POST: LoadUserInfo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LoadUserInfoViewModel loadUserInfoViewModel)
        {
            try
            {

                if (loadUserInfoViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoAccessLevelID;
                bool successUserInfoAccessLevelID = int.TryParse(loadUserInfoViewModel.UserInfoAccessLevelIDString, out userInfoAccessLevelID);
                if (!successUserInfoAccessLevelID)
                {
                    userInfoAccessLevelID = 0;
                }
                loadUserInfoViewModel.UserInfoAccessLevelID = userInfoAccessLevelID;

                if (ModelState.IsValid)
                {

                    LoadUserInfo loadUserInfo = new LoadUserInfo()
                    {
                        UserInfoID = 1,
                        UserInfoUserIdentityName = loadUserInfoViewModel.UserInfoUserIdentityName,
                        UserInfoUserName = loadUserInfoViewModel.UserInfoUserName,
                        UserInfoFullName = loadUserInfoViewModel.UserInfoFullName,
                        UserInfoEmailAddress = loadUserInfoViewModel.UserInfoEmailAddress,
                        UserInfoJobTitle = loadUserInfoViewModel.UserInfoJobTitle,
                        UserInfoActiveYesNo = loadUserInfoViewModel.UserInfoActiveYesNo,
                        UserInfoAccessLevelID = loadUserInfoViewModel.UserInfoAccessLevelID
                    };

                    if (bl.InsertLoadUserInfo(loadUserInfo))
                    {
                        if (loadUserInfo.ErrID == 0)
                        {
                            return RedirectToAction("Edit", "LoadUserInfo", new { id = loadUserInfo.UserInfoID, area = "Admin" });
                        }
                        else
                        {
                            DisplayAlert(loadUserInfo.ErrText);
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(loadUserInfo));
                    }
                }
                BindUserInfo();
            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }
            return View(loadUserInfoViewModel);
        }

        // GET: LoadUserInfo/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            LoadUserInfo loadUserInfo = bl.GetLoadUserInfoById((int)id);
            if (loadUserInfo == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            LoadUserInfoViewModel loadUserInfoViewModel = new LoadUserInfoViewModel()
            {
                UserInfoID = loadUserInfo.UserInfoID,
                UserInfoUserIdentityName = loadUserInfo.UserInfoUserIdentityName,
                UserInfoUserName = loadUserInfo.UserInfoUserName,
                UserInfoFullName = loadUserInfo.UserInfoFullName,
                UserInfoEmailAddress = loadUserInfo.UserInfoEmailAddress,
                UserInfoJobTitle = loadUserInfo.UserInfoJobTitle,
                UserInfoActiveYesNo = loadUserInfo.UserInfoActiveYesNo,
                UserInfoAccessLevelID = loadUserInfo.UserInfoAccessLevelID,
                UserInfoAccessLevelIDString = loadUserInfo.UserInfoAccessLevelID.ToString()
            };
            BindUserInfo();
            return View(loadUserInfoViewModel);

        }

        // POST: LoadUserInfo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, LoadUserInfoViewModel loadUserInfoViewModel)
        {
            try
            {
                if (!id.HasValue)
                {
                    return RedirectToAction("BadRequest", "Error", new { area = "" });
                }

                if (loadUserInfoViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoAccessLevelID;
                bool successUserInfoAccessLevelID = int.TryParse(loadUserInfoViewModel.UserInfoAccessLevelIDString, out userInfoAccessLevelID);
                if (!successUserInfoAccessLevelID)
                {
                    userInfoAccessLevelID = 0;
                }
                loadUserInfoViewModel.UserInfoAccessLevelID = userInfoAccessLevelID;


                if (ModelState.IsValid)
                {
                    LoadUserInfo loadUserInfo = new LoadUserInfo()
                    {
                        UserInfoID = loadUserInfoViewModel.UserInfoID,
                        UserInfoUserIdentityName = loadUserInfoViewModel.UserInfoUserIdentityName,
                        UserInfoUserName = loadUserInfoViewModel.UserInfoUserName,
                        UserInfoFullName = loadUserInfoViewModel.UserInfoFullName,
                        UserInfoEmailAddress = loadUserInfoViewModel.UserInfoEmailAddress,
                        UserInfoJobTitle = loadUserInfoViewModel.UserInfoJobTitle,
                        UserInfoActiveYesNo = loadUserInfoViewModel.UserInfoActiveYesNo,
                        UserInfoAccessLevelID = loadUserInfoViewModel.UserInfoAccessLevelID
                    };

                    if (bl.UpdateLoadUserInfo(loadUserInfo))
                    {
                        if (loadUserInfo.ErrID == 0)
                        {
                            return RedirectToAction("Edit", "LoadUserInfo", new { id = loadUserInfo.UserInfoID, area = "Admin" });
                        }
                        else
                        {
                            DisplayAlert(loadUserInfo.ErrText);

                        }
                    }
                    else
                    {

                        DisplayAlert(MsgText(loadUserInfo));
                    }
                }
                BindUserInfo();
            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }
            return View(loadUserInfoViewModel);
        }


        // POST: LoadUserInfo/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            string msg = string.Empty;

            try
            {
                if (id != 0)
                {
                    LoadUserInfo loadUserInfo = bl.GetLoadUserInfoById(id);
                    if (loadUserInfo != null)
                    {

                        if (bl.DeleteLoadUserInfo(id, loadUserInfo))
                        {
                            if (loadUserInfo.ErrID != 0)
                            {
                                msg = loadUserInfo.ErrText;
                            }
                            else
                            {
                                return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            msg = "UserInfoID cannot be zero.";
                        }
                    }
                    else
                    {
                        msg = "LoadUserInfo is null.";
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

        protected string MsgText(LoadUserInfo loadUserInfo)
        {
            string msg = string.Empty;

            if (loadUserInfo != null)
            {

                Dictionary<string, string>
                isVal = bl.LoadUserInfoIsValid(loadUserInfo);


                foreach (var kvp in isVal)
                    msg += "*\t" + kvp.Value + "\n";

            }
            else
            {
                msg = "LoadUserInfo cannot be null.";
            }

            return msg;
        }

    }


}
