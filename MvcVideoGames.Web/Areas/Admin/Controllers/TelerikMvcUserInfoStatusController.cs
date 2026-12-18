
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
    
    public class TelerikMvcUserInfoStatusController : AdminBaseObjectController
    {
    private IUserInfoStatusBL bl;

    public TelerikMvcUserInfoStatusController()
    {
    bl = new AdminUserInfoStatusBL(new AdminUserInfoStatusXmlRepository());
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

    List<UserInfoStatusViewModel> userInfoStatusViewModels = new List<UserInfoStatusViewModel>();
    IEnumerable<UserInfoStatus> userInfoStatuss = bl.GetUserInfoStatuss();
    foreach (var userInfoStatus in userInfoStatuss)
    {
    userInfoStatusViewModels.Add(new UserInfoStatusViewModel()
    {
    UserInfoStatusID = userInfoStatus.UserInfoStatusID,
UserInfoStatusName = userInfoStatus.UserInfoStatusName,
UserInfoStatusActiveYesNo = userInfoStatus.UserInfoStatusActiveYesNo
    });
    }
    return Json(userInfoStatusViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, UserInfoStatusViewModel userInfoStatusViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoStatusViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoStatus userInfoStatus = new UserInfoStatus()
    {
    UserInfoStatusID = 1,
UserInfoStatusName = userInfoStatusViewModel.UserInfoStatusName,
UserInfoStatusActiveYesNo = userInfoStatusViewModel.UserInfoStatusActiveYesNo
    };

    if (bl.InsertUserInfoStatus(userInfoStatus))
    {
    if (userInfoStatus.ErrID != 0)
    {
    DisplayAlert(userInfoStatus.ErrText);
    }
    else
    {
    userInfoStatusViewModel.UserInfoStatusID = userInfoStatus.UserInfoStatusID;
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoStatus));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoStatusViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, UserInfoStatusViewModel userInfoStatusViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoStatusViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoStatus userInfoStatus = new UserInfoStatus()
    {
    UserInfoStatusID = userInfoStatusViewModel.UserInfoStatusID,
UserInfoStatusName = userInfoStatusViewModel.UserInfoStatusName,
UserInfoStatusActiveYesNo = userInfoStatusViewModel.UserInfoStatusActiveYesNo
    };

    if (bl.UpdateUserInfoStatus(userInfoStatus))
    {
    if (userInfoStatus.ErrID != 0)
    {
    DisplayAlert(userInfoStatus.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoStatus));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoStatusViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, UserInfoStatusViewModel userInfoStatusViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoStatusViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoStatus userInfoStatus = bl.GetUserInfoStatusById(userInfoStatusViewModel.UserInfoStatusID);

    if (bl.DeleteUserInfoStatus(userInfoStatus.UserInfoStatusID, userInfoStatus))
    {
    if (userInfoStatus.ErrID != 0)
    {
    DisplayAlert(userInfoStatus.ErrText);
    }
    }
    else
    {
    DisplayAlert("UserInfoStatusID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoStatusViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(UserInfoStatus userInfoStatus)
    {
    string msg = string.Empty;

    if (userInfoStatus != null)
    {

    Dictionary<string, string>
    isVal = bl.UserInfoStatusIsValid(userInfoStatus);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "UserInfoStatus cannot be null.";
    }

    return msg;
    }

    }
  
    }
  