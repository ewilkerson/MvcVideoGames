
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
    
    public class TelerikMvc2UserInfoStatusController : AdminBaseObjectController
    {
    // GET: UserInfoStatus
    private IUserInfoStatusBL bl;

    public TelerikMvc2UserInfoStatusController()
    {
    bl = new AdminUserInfoStatusBL(new AdminUserInfoStatusXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(userInfoStatusViewModels);
    }

    // GET: UserInfoStatus/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoStatus userInfoStatus = bl.GetUserInfoStatusById((int)id);
    if (userInfoStatus == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoStatusViewModel userInfoStatusViewModel = new UserInfoStatusViewModel()
    {
    UserInfoStatusID = userInfoStatus.UserInfoStatusID,
UserInfoStatusName = userInfoStatus.UserInfoStatusName,
UserInfoStatusActiveYesNo = userInfoStatus.UserInfoStatusActiveYesNo
    };

    return View(userInfoStatusViewModel);

    }


    // GET: UserInfoStatus/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: UserInfoStatus/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(UserInfoStatusViewModel userInfoStatusViewModel)
    {
    try
    {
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
    if (userInfoStatus.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoStatus", new { id = userInfoStatus.UserInfoStatusID, area = "Admin" });
    }
    else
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
    return View(userInfoStatusViewModel);
    }

    // GET: UserInfoStatus/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoStatus userInfoStatus = bl.GetUserInfoStatusById((int)id);
    if (userInfoStatus == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoStatusViewModel userInfoStatusViewModel = new UserInfoStatusViewModel()
    {
    UserInfoStatusID = userInfoStatus.UserInfoStatusID,
UserInfoStatusName = userInfoStatus.UserInfoStatusName,
UserInfoStatusActiveYesNo = userInfoStatus.UserInfoStatusActiveYesNo
    };

    return View(userInfoStatusViewModel);

    }

    // POST: UserInfoStatus/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, UserInfoStatusViewModel userInfoStatusViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (userInfoStatus.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoStatus", new { id = userInfoStatus.UserInfoStatusID, area = "Admin" });
    }
    else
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
    return View(userInfoStatusViewModel);
    }


    // POST: UserInfoStatus/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    UserInfoStatus userInfoStatus = bl.GetUserInfoStatusById(id);
    if (userInfoStatus != null)
    {

    if (bl.DeleteUserInfoStatus(id, userInfoStatus))
    {
    if (userInfoStatus.ErrID != 0)
    {
    msg = userInfoStatus.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "UserInfoStatusID cannot be zero.";
    }
    }
    else
    {
    msg = "UserInfoStatus is null.";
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
  