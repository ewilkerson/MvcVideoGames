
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
    
    public class TelerikMvc2UserInfoUserInfoCompanyXrefController : AdminBaseObjectController
    {
    // GET: UserInfoUserInfoCompanyXref
    private IUserInfoUserInfoCompanyXrefBL bl;

    public TelerikMvc2UserInfoUserInfoCompanyXrefController()
    {
    bl = new AdminUserInfoUserInfoCompanyXrefBL(new AdminUserInfoUserInfoCompanyXrefXmlRepository());
    }

    public ActionResult Index()
    {
    List<UserInfoUserInfoCompanyXrefViewModel> userInfoUserInfoCompanyXrefViewModels = new List<UserInfoUserInfoCompanyXrefViewModel>();
    IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefs = bl.GetUserInfoUserInfoCompanyXrefs();
    foreach (var userInfoUserInfoCompanyXref in userInfoUserInfoCompanyXrefs)
    {
    userInfoUserInfoCompanyXrefViewModels.Add(new UserInfoUserInfoCompanyXrefViewModel()
    {
    UserInfoUserInfoCompanyXrefID = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefID,
UserInfoID = userInfoUserInfoCompanyXref.UserInfoID,
UserInfoCompanyID = userInfoUserInfoCompanyXref.UserInfoCompanyID,
UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
UserInfoUserInfoCompanyXrefActiveYesNo = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefActiveYesNo
    });
    }


    return View(userInfoUserInfoCompanyXrefViewModels);
    }

    // GET: UserInfoUserInfoCompanyXref/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoUserInfoCompanyXref userInfoUserInfoCompanyXref = bl.GetUserInfoUserInfoCompanyXrefById((int)id);
    if (userInfoUserInfoCompanyXref == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoUserInfoCompanyXrefViewModel userInfoUserInfoCompanyXrefViewModel = new UserInfoUserInfoCompanyXrefViewModel()
    {
    UserInfoUserInfoCompanyXrefID = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefID,
UserInfoID = userInfoUserInfoCompanyXref.UserInfoID,
UserInfoCompanyID = userInfoUserInfoCompanyXref.UserInfoCompanyID,
UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
UserInfoUserInfoCompanyXrefActiveYesNo = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefActiveYesNo
    };

    return View(userInfoUserInfoCompanyXrefViewModel);

    }


    // GET: UserInfoUserInfoCompanyXref/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: UserInfoUserInfoCompanyXref/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(UserInfoUserInfoCompanyXrefViewModel userInfoUserInfoCompanyXrefViewModel)
    {
    try
    {
    if (userInfoUserInfoCompanyXrefViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoUserInfoCompanyXref userInfoUserInfoCompanyXref = new UserInfoUserInfoCompanyXref()
    {
    UserInfoUserInfoCompanyXrefID = 1,
UserInfoID = userInfoUserInfoCompanyXrefViewModel.UserInfoID,
UserInfoCompanyID = userInfoUserInfoCompanyXrefViewModel.UserInfoCompanyID,
UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo = userInfoUserInfoCompanyXrefViewModel.UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
UserInfoUserInfoCompanyXrefActiveYesNo = userInfoUserInfoCompanyXrefViewModel.UserInfoUserInfoCompanyXrefActiveYesNo
    };

    if (bl.InsertUserInfoUserInfoCompanyXref(userInfoUserInfoCompanyXref))
    {
    if (userInfoUserInfoCompanyXref.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoUserInfoCompanyXref", new { id = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfoUserInfoCompanyXref.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoUserInfoCompanyXref));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoUserInfoCompanyXrefViewModel);
    }

    // GET: UserInfoUserInfoCompanyXref/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoUserInfoCompanyXref userInfoUserInfoCompanyXref = bl.GetUserInfoUserInfoCompanyXrefById((int)id);
    if (userInfoUserInfoCompanyXref == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoUserInfoCompanyXrefViewModel userInfoUserInfoCompanyXrefViewModel = new UserInfoUserInfoCompanyXrefViewModel()
    {
    UserInfoUserInfoCompanyXrefID = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefID,
UserInfoID = userInfoUserInfoCompanyXref.UserInfoID,
UserInfoCompanyID = userInfoUserInfoCompanyXref.UserInfoCompanyID,
UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
UserInfoUserInfoCompanyXrefActiveYesNo = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefActiveYesNo
    };

    return View(userInfoUserInfoCompanyXrefViewModel);

    }

    // POST: UserInfoUserInfoCompanyXref/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, UserInfoUserInfoCompanyXrefViewModel userInfoUserInfoCompanyXrefViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (userInfoUserInfoCompanyXrefViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoUserInfoCompanyXref userInfoUserInfoCompanyXref = new UserInfoUserInfoCompanyXref()
    {
    UserInfoUserInfoCompanyXrefID = userInfoUserInfoCompanyXrefViewModel.UserInfoUserInfoCompanyXrefID,
UserInfoID = userInfoUserInfoCompanyXrefViewModel.UserInfoID,
UserInfoCompanyID = userInfoUserInfoCompanyXrefViewModel.UserInfoCompanyID,
UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo = userInfoUserInfoCompanyXrefViewModel.UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
UserInfoUserInfoCompanyXrefActiveYesNo = userInfoUserInfoCompanyXrefViewModel.UserInfoUserInfoCompanyXrefActiveYesNo
    };

    if (bl.UpdateUserInfoUserInfoCompanyXref(userInfoUserInfoCompanyXref))
    {
    if (userInfoUserInfoCompanyXref.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoUserInfoCompanyXref", new { id = userInfoUserInfoCompanyXref.UserInfoUserInfoCompanyXrefID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfoUserInfoCompanyXref.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(userInfoUserInfoCompanyXref));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoUserInfoCompanyXrefViewModel);
    }


    // POST: UserInfoUserInfoCompanyXref/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    UserInfoUserInfoCompanyXref userInfoUserInfoCompanyXref = bl.GetUserInfoUserInfoCompanyXrefById(id);
    if (userInfoUserInfoCompanyXref != null)
    {

    if (bl.DeleteUserInfoUserInfoCompanyXref(id, userInfoUserInfoCompanyXref))
    {
    if (userInfoUserInfoCompanyXref.ErrID != 0)
    {
    msg = userInfoUserInfoCompanyXref.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "UserInfoUserInfoCompanyXrefID cannot be zero.";
    }
    }
    else
    {
    msg = "UserInfoUserInfoCompanyXref is null.";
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

    protected string MsgText(UserInfoUserInfoCompanyXref userInfoUserInfoCompanyXref)
    {
    string msg = string.Empty;

    if (userInfoUserInfoCompanyXref != null)
    {

    Dictionary<string, string>
    isVal = bl.UserInfoUserInfoCompanyXrefIsValid(userInfoUserInfoCompanyXref);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "UserInfoUserInfoCompanyXref cannot be null.";
    }

    return msg;
    }

    }

  
    }
  