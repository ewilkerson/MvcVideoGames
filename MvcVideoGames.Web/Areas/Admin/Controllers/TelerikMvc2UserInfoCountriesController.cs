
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
    
    public class TelerikMvc2UserInfoCountriesController : AdminBaseObjectController
    {
    // GET: UserInfoCountries
    private IUserInfoCountriesBL bl;

    public TelerikMvc2UserInfoCountriesController()
    {
    bl = new AdminUserInfoCountriesBL(new AdminUserInfoCountriesXmlRepository());
    }

    public ActionResult Index()
    {
    List<UserInfoCountriesViewModel> userInfoCountriesViewModels = new List<UserInfoCountriesViewModel>();
    IEnumerable<UserInfoCountries> userInfoCountriess = bl.GetUserInfoCountriess();
    foreach (var userInfoCountries in userInfoCountriess)
    {
    userInfoCountriesViewModels.Add(new UserInfoCountriesViewModel()
    {
    UserInfoCountriesID = userInfoCountries.UserInfoCountriesID,
UserInfoCountriesName = userInfoCountries.UserInfoCountriesName,
UserInfoCountriesActiveYesNo = userInfoCountries.UserInfoCountriesActiveYesNo
    });
    }


    return View(userInfoCountriesViewModels);
    }

    // GET: UserInfoCountries/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoCountries userInfoCountries = bl.GetUserInfoCountriesById((int)id);
    if (userInfoCountries == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoCountriesViewModel userInfoCountriesViewModel = new UserInfoCountriesViewModel()
    {
    UserInfoCountriesID = userInfoCountries.UserInfoCountriesID,
UserInfoCountriesName = userInfoCountries.UserInfoCountriesName,
UserInfoCountriesActiveYesNo = userInfoCountries.UserInfoCountriesActiveYesNo
    };

    return View(userInfoCountriesViewModel);

    }


    // GET: UserInfoCountries/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: UserInfoCountries/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(UserInfoCountriesViewModel userInfoCountriesViewModel)
    {
    try
    {
    if (userInfoCountriesViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoCountries userInfoCountries = new UserInfoCountries()
    {
    UserInfoCountriesID = 1,
UserInfoCountriesName = userInfoCountriesViewModel.UserInfoCountriesName,
UserInfoCountriesActiveYesNo = userInfoCountriesViewModel.UserInfoCountriesActiveYesNo
    };

    if (bl.InsertUserInfoCountries(userInfoCountries))
    {
    if (userInfoCountries.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoCountries", new { id = userInfoCountries.UserInfoCountriesID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfoCountries.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoCountries));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoCountriesViewModel);
    }

    // GET: UserInfoCountries/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoCountries userInfoCountries = bl.GetUserInfoCountriesById((int)id);
    if (userInfoCountries == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoCountriesViewModel userInfoCountriesViewModel = new UserInfoCountriesViewModel()
    {
    UserInfoCountriesID = userInfoCountries.UserInfoCountriesID,
UserInfoCountriesName = userInfoCountries.UserInfoCountriesName,
UserInfoCountriesActiveYesNo = userInfoCountries.UserInfoCountriesActiveYesNo
    };

    return View(userInfoCountriesViewModel);

    }

    // POST: UserInfoCountries/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, UserInfoCountriesViewModel userInfoCountriesViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (userInfoCountriesViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoCountries userInfoCountries = new UserInfoCountries()
    {
    UserInfoCountriesID = userInfoCountriesViewModel.UserInfoCountriesID,
UserInfoCountriesName = userInfoCountriesViewModel.UserInfoCountriesName,
UserInfoCountriesActiveYesNo = userInfoCountriesViewModel.UserInfoCountriesActiveYesNo
    };

    if (bl.UpdateUserInfoCountries(userInfoCountries))
    {
    if (userInfoCountries.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoCountries", new { id = userInfoCountries.UserInfoCountriesID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfoCountries.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(userInfoCountries));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoCountriesViewModel);
    }


    // POST: UserInfoCountries/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    UserInfoCountries userInfoCountries = bl.GetUserInfoCountriesById(id);
    if (userInfoCountries != null)
    {

    if (bl.DeleteUserInfoCountries(id, userInfoCountries))
    {
    if (userInfoCountries.ErrID != 0)
    {
    msg = userInfoCountries.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "UserInfoCountriesID cannot be zero.";
    }
    }
    else
    {
    msg = "UserInfoCountries is null.";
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

    protected string MsgText(UserInfoCountries userInfoCountries)
    {
    string msg = string.Empty;

    if (userInfoCountries != null)
    {

    Dictionary<string, string>
    isVal = bl.UserInfoCountriesIsValid(userInfoCountries);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "UserInfoCountries cannot be null.";
    }

    return msg;
    }

    }

  
    }
  