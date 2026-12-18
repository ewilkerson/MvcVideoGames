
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
    
    public class TelerikMvc2UserInfoController : AdminBaseObjectController
    {
    // GET: UserInfo
    private IUserInfoBL bl;

    public TelerikMvc2UserInfoController()
    {
    bl = new AdminUserInfoBL(new AdminUserInfoXmlRepository());
    }

    public ActionResult Index()
    {
    List<UserInfoViewModel> userInfoViewModels = new List<UserInfoViewModel>();
    IEnumerable<UserInfo> userInfos = bl.GetUserInfos();
    foreach (var userInfo in userInfos)
    {
    userInfoViewModels.Add(new UserInfoViewModel()
    {
    UserInfoID = userInfo.UserInfoID,
UserInfoUserIdentityName = userInfo.UserInfoUserIdentityName,
UserInfoUserName = userInfo.UserInfoUserName,
UserInfoFullName = userInfo.UserInfoFullName,
UserInfoEmailAddress = userInfo.UserInfoEmailAddress,
UserInfoJobTitle = userInfo.UserInfoJobTitle,
UserInfoActiveYesNo = userInfo.UserInfoActiveYesNo
    });
    }


    return View(userInfoViewModels);
    }

    // GET: UserInfo/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfo userInfo = bl.GetUserInfoById((int)id);
    if (userInfo == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoViewModel userInfoViewModel = new UserInfoViewModel()
    {
    UserInfoID = userInfo.UserInfoID,
UserInfoUserIdentityName = userInfo.UserInfoUserIdentityName,
UserInfoUserName = userInfo.UserInfoUserName,
UserInfoFullName = userInfo.UserInfoFullName,
UserInfoEmailAddress = userInfo.UserInfoEmailAddress,
UserInfoJobTitle = userInfo.UserInfoJobTitle,
UserInfoActiveYesNo = userInfo.UserInfoActiveYesNo
    };

    return View(userInfoViewModel);

    }


    // GET: UserInfo/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: UserInfo/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(UserInfoViewModel userInfoViewModel)
    {
    try
    {
    if (userInfoViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfo userInfo = new UserInfo()
    {
    UserInfoID = 1,
UserInfoUserIdentityName = userInfoViewModel.UserInfoUserIdentityName,
UserInfoUserName = userInfoViewModel.UserInfoUserName,
UserInfoFullName = userInfoViewModel.UserInfoFullName,
UserInfoEmailAddress = userInfoViewModel.UserInfoEmailAddress,
UserInfoJobTitle = userInfoViewModel.UserInfoJobTitle,
UserInfoActiveYesNo = userInfoViewModel.UserInfoActiveYesNo
    };

    if (bl.InsertUserInfo(userInfo))
    {
    if (userInfo.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfo", new { id = userInfo.UserInfoID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfo.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfo));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoViewModel);
    }

    // GET: UserInfo/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfo userInfo = bl.GetUserInfoById((int)id);
    if (userInfo == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoViewModel userInfoViewModel = new UserInfoViewModel()
    {
    UserInfoID = userInfo.UserInfoID,
UserInfoUserIdentityName = userInfo.UserInfoUserIdentityName,
UserInfoUserName = userInfo.UserInfoUserName,
UserInfoFullName = userInfo.UserInfoFullName,
UserInfoEmailAddress = userInfo.UserInfoEmailAddress,
UserInfoJobTitle = userInfo.UserInfoJobTitle,
UserInfoActiveYesNo = userInfo.UserInfoActiveYesNo
    };

    return View(userInfoViewModel);

    }

    // POST: UserInfo/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, UserInfoViewModel userInfoViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (userInfoViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfo userInfo = new UserInfo()
    {
    UserInfoID = userInfoViewModel.UserInfoID,
UserInfoUserIdentityName = userInfoViewModel.UserInfoUserIdentityName,
UserInfoUserName = userInfoViewModel.UserInfoUserName,
UserInfoFullName = userInfoViewModel.UserInfoFullName,
UserInfoEmailAddress = userInfoViewModel.UserInfoEmailAddress,
UserInfoJobTitle = userInfoViewModel.UserInfoJobTitle,
UserInfoActiveYesNo = userInfoViewModel.UserInfoActiveYesNo
    };

    if (bl.UpdateUserInfo(userInfo))
    {
    if (userInfo.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfo", new { id = userInfo.UserInfoID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfo.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(userInfo));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoViewModel);
    }


    // POST: UserInfo/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    UserInfo userInfo = bl.GetUserInfoById(id);
    if (userInfo != null)
    {

    if (bl.DeleteUserInfo(id, userInfo))
    {
    if (userInfo.ErrID != 0)
    {
    msg = userInfo.ErrText;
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
    msg = "UserInfo is null.";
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

    protected string MsgText(UserInfo userInfo)
    {
    string msg = string.Empty;

    if (userInfo != null)
    {

    Dictionary<string, string>
    isVal = bl.UserInfoIsValid(userInfo);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "UserInfo cannot be null.";
    }

    return msg;
    }

    }

  
    }
  