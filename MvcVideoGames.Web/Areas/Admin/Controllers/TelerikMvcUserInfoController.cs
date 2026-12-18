
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using System.IO;
    using System.Web.UI.WebControls;
    using Kendo.Mvc.Extensions;
    using Kendo.Mvc.UI;
    using MvcVideoGames.Web.Areas.Admin.Models;
    using MvcVideoGames.BL;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;
    using MvcVideoGames.Repository;

    namespace MvcVideoGames.Web.Areas.Admin.Controllers
    {
    
    public class TelerikMvcUserInfoController : AdminBaseObjectController
    {
    private IUserInfoBL bl;

    public TelerikMvcUserInfoController()
    {
    bl = new AdminUserInfoBL(new AdminUserInfoXmlRepository());
    }

    // GET: TelerikMvcGrid
    public ActionResult Index()
    {
    return View();
    }

    public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    return Json(userInfoViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, UserInfoViewModel userInfoViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (userInfo.ErrID != 0)
    {
    DisplayAlert(userInfo.ErrText);
    }
    else
    {
    userInfoViewModel.UserInfoID = userInfo.UserInfoID;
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

    return Json(new[] { userInfoViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, UserInfoViewModel userInfoViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (userInfo.ErrID != 0)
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

    return Json(new[] { userInfoViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, UserInfoViewModel userInfoViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfo userInfo = bl.GetUserInfoById(userInfoViewModel.UserInfoID);

    if (bl.DeleteUserInfo(userInfo.UserInfoID, userInfo))
    {
    if (userInfo.ErrID != 0)
    {
    DisplayAlert(userInfo.ErrText);
    }
    }
    else
    {
    DisplayAlert("UserInfoID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoViewModel }.ToDataSourceResult(request, ModelState));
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
  