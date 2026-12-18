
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
    
    public class TelerikMvc2UserInfoUserInfoAccessLevelXrefController : AdminBaseObjectController
    {
    // GET: UserInfoUserInfoAccessLevelXref
    private IUserInfoUserInfoAccessLevelXrefBL bl;

    public TelerikMvc2UserInfoUserInfoAccessLevelXrefController()
    {
    bl = new AdminUserInfoUserInfoAccessLevelXrefBL(new AdminUserInfoUserInfoAccessLevelXrefXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(userInfoUserInfoAccessLevelXrefViewModels);
    }

    // GET: UserInfoUserInfoAccessLevelXref/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoUserInfoAccessLevelXref userInfoUserInfoAccessLevelXref = bl.GetUserInfoUserInfoAccessLevelXrefById((int)id);
    if (userInfoUserInfoAccessLevelXref == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoUserInfoAccessLevelXrefViewModel userInfoUserInfoAccessLevelXrefViewModel = new UserInfoUserInfoAccessLevelXrefViewModel()
    {
    UserInfoUserInfoAccessLevelXrefID = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefID,
UserInfoID = userInfoUserInfoAccessLevelXref.UserInfoID,
UserInfoAccessLevelID = userInfoUserInfoAccessLevelXref.UserInfoAccessLevelID,
UserInfoUserInfoAccessLevelXrefActiveYesNo = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefActiveYesNo
    };

    return View(userInfoUserInfoAccessLevelXrefViewModel);

    }


    // GET: UserInfoUserInfoAccessLevelXref/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: UserInfoUserInfoAccessLevelXref/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(UserInfoUserInfoAccessLevelXrefViewModel userInfoUserInfoAccessLevelXrefViewModel)
    {
    try
    {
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
    if (userInfoUserInfoAccessLevelXref.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoUserInfoAccessLevelXref", new { id = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefID, area = "Admin" });
    }
    else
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
    return View(userInfoUserInfoAccessLevelXrefViewModel);
    }

    // GET: UserInfoUserInfoAccessLevelXref/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoUserInfoAccessLevelXref userInfoUserInfoAccessLevelXref = bl.GetUserInfoUserInfoAccessLevelXrefById((int)id);
    if (userInfoUserInfoAccessLevelXref == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoUserInfoAccessLevelXrefViewModel userInfoUserInfoAccessLevelXrefViewModel = new UserInfoUserInfoAccessLevelXrefViewModel()
    {
    UserInfoUserInfoAccessLevelXrefID = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefID,
UserInfoID = userInfoUserInfoAccessLevelXref.UserInfoID,
UserInfoAccessLevelID = userInfoUserInfoAccessLevelXref.UserInfoAccessLevelID,
UserInfoUserInfoAccessLevelXrefActiveYesNo = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefActiveYesNo
    };

    return View(userInfoUserInfoAccessLevelXrefViewModel);

    }

    // POST: UserInfoUserInfoAccessLevelXref/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, UserInfoUserInfoAccessLevelXrefViewModel userInfoUserInfoAccessLevelXrefViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (userInfoUserInfoAccessLevelXref.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoUserInfoAccessLevelXref", new { id = userInfoUserInfoAccessLevelXref.UserInfoUserInfoAccessLevelXrefID, area = "Admin" });
    }
    else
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
    return View(userInfoUserInfoAccessLevelXrefViewModel);
    }


    // POST: UserInfoUserInfoAccessLevelXref/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    UserInfoUserInfoAccessLevelXref userInfoUserInfoAccessLevelXref = bl.GetUserInfoUserInfoAccessLevelXrefById(id);
    if (userInfoUserInfoAccessLevelXref != null)
    {

    if (bl.DeleteUserInfoUserInfoAccessLevelXref(id, userInfoUserInfoAccessLevelXref))
    {
    if (userInfoUserInfoAccessLevelXref.ErrID != 0)
    {
    msg = userInfoUserInfoAccessLevelXref.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "UserInfoUserInfoAccessLevelXrefID cannot be zero.";
    }
    }
    else
    {
    msg = "UserInfoUserInfoAccessLevelXref is null.";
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
  