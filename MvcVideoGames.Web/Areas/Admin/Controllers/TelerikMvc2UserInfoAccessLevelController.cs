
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
    
    public class TelerikMvc2UserInfoAccessLevelController : AdminBaseObjectController
    {
    // GET: UserInfoAccessLevel
    private IUserInfoAccessLevelBL bl;

    public TelerikMvc2UserInfoAccessLevelController()
    {
    bl = new AdminUserInfoAccessLevelBL(new AdminUserInfoAccessLevelXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(userInfoAccessLevelViewModels);
    }

    // GET: UserInfoAccessLevel/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoAccessLevel userInfoAccessLevel = bl.GetUserInfoAccessLevelById((int)id);
    if (userInfoAccessLevel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoAccessLevelViewModel userInfoAccessLevelViewModel = new UserInfoAccessLevelViewModel()
    {
    UserInfoAccessLevelID = userInfoAccessLevel.UserInfoAccessLevelID,
UserInfoAccessLevelName = userInfoAccessLevel.UserInfoAccessLevelName,
UserInfoAccessLevelNum = userInfoAccessLevel.UserInfoAccessLevelNum,
UserInfoAccessLevelActiveYesNo = userInfoAccessLevel.UserInfoAccessLevelActiveYesNo
    };

    return View(userInfoAccessLevelViewModel);

    }


    // GET: UserInfoAccessLevel/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: UserInfoAccessLevel/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(UserInfoAccessLevelViewModel userInfoAccessLevelViewModel)
    {
    try
    {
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
    if (userInfoAccessLevel.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoAccessLevel", new { id = userInfoAccessLevel.UserInfoAccessLevelID, area = "Admin" });
    }
    else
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
    return View(userInfoAccessLevelViewModel);
    }

    // GET: UserInfoAccessLevel/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoAccessLevel userInfoAccessLevel = bl.GetUserInfoAccessLevelById((int)id);
    if (userInfoAccessLevel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoAccessLevelViewModel userInfoAccessLevelViewModel = new UserInfoAccessLevelViewModel()
    {
    UserInfoAccessLevelID = userInfoAccessLevel.UserInfoAccessLevelID,
UserInfoAccessLevelName = userInfoAccessLevel.UserInfoAccessLevelName,
UserInfoAccessLevelNum = userInfoAccessLevel.UserInfoAccessLevelNum,
UserInfoAccessLevelActiveYesNo = userInfoAccessLevel.UserInfoAccessLevelActiveYesNo
    };

    return View(userInfoAccessLevelViewModel);

    }

    // POST: UserInfoAccessLevel/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, UserInfoAccessLevelViewModel userInfoAccessLevelViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (userInfoAccessLevel.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoAccessLevel", new { id = userInfoAccessLevel.UserInfoAccessLevelID, area = "Admin" });
    }
    else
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
    return View(userInfoAccessLevelViewModel);
    }


    // POST: UserInfoAccessLevel/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    UserInfoAccessLevel userInfoAccessLevel = bl.GetUserInfoAccessLevelById(id);
    if (userInfoAccessLevel != null)
    {

    if (bl.DeleteUserInfoAccessLevel(id, userInfoAccessLevel))
    {
    if (userInfoAccessLevel.ErrID != 0)
    {
    msg = userInfoAccessLevel.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "UserInfoAccessLevelID cannot be zero.";
    }
    }
    else
    {
    msg = "UserInfoAccessLevel is null.";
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
  