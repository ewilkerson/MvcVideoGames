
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
    
    public class TelerikMvcUserInfoAccessLevelController : AdminBaseObjectController
    {
    private IUserInfoAccessLevelBL bl;

    public TelerikMvcUserInfoAccessLevelController()
    {
    bl = new AdminUserInfoAccessLevelBL(new AdminUserInfoAccessLevelXmlRepository());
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

    List<UserInfoAccessLevelViewModel> userInfoAccessLevelViewModels = new List<UserInfoAccessLevelViewModel>();
    IEnumerable<UserInfoAccessLevel> userInfoAccessLevels = bl.GetUserInfoAccessLevels();
    foreach (var userInfoAccessLevel in userInfoAccessLevels)
    {
    userInfoAccessLevelViewModels.Add(new UserInfoAccessLevelViewModel()
    {
    UserInfoAccessLevelID = userInfoAccessLevel.UserInfoAccessLevelID,
UserInfoAccessLevelName = userInfoAccessLevel.UserInfoAccessLevelName,
UserInfoAccessLevelNum = userInfoAccessLevel.UserInfoAccessLevelNum,
UserInfoAccessLevelActiveYesNo = userInfoAccessLevel.UserInfoAccessLevelActiveYesNo
    });
    }
    return Json(userInfoAccessLevelViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, UserInfoAccessLevelViewModel userInfoAccessLevelViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoAccessLevelViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoAccessLevel userInfoAccessLevel = new UserInfoAccessLevel()
    {
    UserInfoAccessLevelID = 1,
UserInfoAccessLevelName = userInfoAccessLevelViewModel.UserInfoAccessLevelName,
UserInfoAccessLevelNum = userInfoAccessLevelViewModel.UserInfoAccessLevelNum,
UserInfoAccessLevelActiveYesNo = userInfoAccessLevelViewModel.UserInfoAccessLevelActiveYesNo
    };

    if (bl.InsertUserInfoAccessLevel(userInfoAccessLevel))
    {
    if (userInfoAccessLevel.ErrID != 0)
    {
    DisplayAlert(userInfoAccessLevel.ErrText);
    }
    else
    {
    userInfoAccessLevelViewModel.UserInfoAccessLevelID = userInfoAccessLevel.UserInfoAccessLevelID;
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoAccessLevel));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoAccessLevelViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, UserInfoAccessLevelViewModel userInfoAccessLevelViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoAccessLevelViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoAccessLevel userInfoAccessLevel = new UserInfoAccessLevel()
    {
    UserInfoAccessLevelID = userInfoAccessLevelViewModel.UserInfoAccessLevelID,
UserInfoAccessLevelName = userInfoAccessLevelViewModel.UserInfoAccessLevelName,
UserInfoAccessLevelNum = userInfoAccessLevelViewModel.UserInfoAccessLevelNum,
UserInfoAccessLevelActiveYesNo = userInfoAccessLevelViewModel.UserInfoAccessLevelActiveYesNo
    };

    if (bl.UpdateUserInfoAccessLevel(userInfoAccessLevel))
    {
    if (userInfoAccessLevel.ErrID != 0)
    {
    DisplayAlert(userInfoAccessLevel.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoAccessLevel));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoAccessLevelViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, UserInfoAccessLevelViewModel userInfoAccessLevelViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoAccessLevelViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoAccessLevel userInfoAccessLevel = bl.GetUserInfoAccessLevelById(userInfoAccessLevelViewModel.UserInfoAccessLevelID);

    if (bl.DeleteUserInfoAccessLevel(userInfoAccessLevel.UserInfoAccessLevelID, userInfoAccessLevel))
    {
    if (userInfoAccessLevel.ErrID != 0)
    {
    DisplayAlert(userInfoAccessLevel.ErrText);
    }
    }
    else
    {
    DisplayAlert("UserInfoAccessLevelID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoAccessLevelViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(UserInfoAccessLevel userInfoAccessLevel)
    {
    string msg = string.Empty;

    if (userInfoAccessLevel != null)
    {

    Dictionary<string, string>
    isVal = bl.UserInfoAccessLevelIsValid(userInfoAccessLevel);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "UserInfoAccessLevel cannot be null.";
    }

    return msg;
    }

    }
  
    }
  