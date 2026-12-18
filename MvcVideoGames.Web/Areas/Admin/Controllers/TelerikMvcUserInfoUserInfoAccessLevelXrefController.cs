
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
    
    public class TelerikMvcUserInfoUserInfoAccessLevelXrefController : AdminBaseObjectController
    {
    private IUserInfoUserInfoAccessLevelXrefBL bl;

    public TelerikMvcUserInfoUserInfoAccessLevelXrefController()
    {
    bl = new AdminUserInfoUserInfoAccessLevelXrefBL(new AdminUserInfoUserInfoAccessLevelXrefXmlRepository());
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

    List<UserInfoUserInfoAccessLevelXrefViewModel> userInfoUserInfoAccessLevelXrefViewModels = new List<UserInfoUserInfoAccessLevelXrefViewModel>();
    IEnumerable<UserInfoUserInfoAccessLevelXref> userInfoUserInfoAccessLevelXrefs = bl.GetUserInfoUserInfoAccessLevelXrefs();
    foreach (var userInfoUserInfoAccessLevelXref in userInfoUserInfoAccessLevelXrefs)
    {
    userInfoUserInfoAccessLevelXrefViewModels.Add(new UserInfoUserInfoAccessLevelXrefViewModel()
    {
    UserInfoUserInfoAccessLevelXrefID = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefID,
UserInfoID = userInfoUserInfoAccessLevelXref.UserInfoID,
UserInfoAccessLevelID = userInfoUserInfoAccessLevelXref.UserInfoAccessLevelID,
UserInfoUserInfoAccessLevelXrefActiveYesNo = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefActiveYesNo
    });
    }
    return Json(userInfoUserInfoAccessLevelXrefViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, UserInfoUserInfoAccessLevelXrefViewModel userInfoUserInfoAccessLevelXrefViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoUserInfoAccessLevelXrefViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoUserInfoAccessLevelXref userInfoUserInfoAccessLevelXref = new UserInfoUserInfoAccessLevelXref()
    {
    UserInfoUserInfoAccessLevelXrefID = 1,
UserInfoID = userInfoUserInfoAccessLevelXrefViewModel.UserInfoID,
UserInfoAccessLevelID = userInfoUserInfoAccessLevelXrefViewModel.UserInfoAccessLevelID,
UserInfoUserInfoAccessLevelXrefActiveYesNo = userInfoUserInfoAccessLevelXrefViewModel.UserInfoUserInfoAccessLevelXrefActiveYesNo
    };

    if (bl.InsertUserInfoUserInfoAccessLevelXref(userInfoUserInfoAccessLevelXref))
    {
    if (userInfoUserInfoAccessLevelXref.ErrID != 0)
    {
    DisplayAlert(userInfoUserInfoAccessLevelXref.ErrText);
    }
    else
    {
    userInfoUserInfoAccessLevelXrefViewModel.UserInfoUserInfoAccessLevelXrefID = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefID;
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoUserInfoAccessLevelXref));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoUserInfoAccessLevelXrefViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, UserInfoUserInfoAccessLevelXrefViewModel userInfoUserInfoAccessLevelXrefViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoUserInfoAccessLevelXrefViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoUserInfoAccessLevelXref userInfoUserInfoAccessLevelXref = new UserInfoUserInfoAccessLevelXref()
    {
    UserInfoUserInfoAccessLevelXrefID = userInfoUserInfoAccessLevelXrefViewModel.UserInfoUserInfoAccessLevelXrefID,
UserInfoID = userInfoUserInfoAccessLevelXrefViewModel.UserInfoID,
UserInfoAccessLevelID = userInfoUserInfoAccessLevelXrefViewModel.UserInfoAccessLevelID,
UserInfoUserInfoAccessLevelXrefActiveYesNo = userInfoUserInfoAccessLevelXrefViewModel.UserInfoUserInfoAccessLevelXrefActiveYesNo
    };

    if (bl.UpdateUserInfoUserInfoAccessLevelXref(userInfoUserInfoAccessLevelXref))
    {
    if (userInfoUserInfoAccessLevelXref.ErrID != 0)
    {
    DisplayAlert(userInfoUserInfoAccessLevelXref.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoUserInfoAccessLevelXref));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoUserInfoAccessLevelXrefViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, UserInfoUserInfoAccessLevelXrefViewModel userInfoUserInfoAccessLevelXrefViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoUserInfoAccessLevelXrefViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoUserInfoAccessLevelXref userInfoUserInfoAccessLevelXref = bl.GetUserInfoUserInfoAccessLevelXrefById(userInfoUserInfoAccessLevelXrefViewModel.UserInfoUserInfoAccessLevelXrefID);

    if (bl.DeleteUserInfoUserInfoAccessLevelXref(userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefID, userInfoUserInfoAccessLevelXref))
    {
    if (userInfoUserInfoAccessLevelXref.ErrID != 0)
    {
    DisplayAlert(userInfoUserInfoAccessLevelXref.ErrText);
    }
    }
    else
    {
    DisplayAlert("UserInfoUserInfoAccessLevelXrefID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoUserInfoAccessLevelXrefViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(UserInfoUserInfoAccessLevelXref userInfoUserInfoAccessLevelXref)
    {
    string msg = string.Empty;

    if (userInfoUserInfoAccessLevelXref != null)
    {

    Dictionary<string, string>
    isVal = bl.UserInfoUserInfoAccessLevelXrefIsValid(userInfoUserInfoAccessLevelXref);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "UserInfoUserInfoAccessLevelXref cannot be null.";
    }

    return msg;
    }

    }
  
    }
  