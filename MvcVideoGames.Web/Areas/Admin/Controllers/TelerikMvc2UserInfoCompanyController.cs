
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
    
    public class TelerikMvc2UserInfoCompanyController : AdminBaseObjectController
    {
    // GET: UserInfoCompany
    private IUserInfoCompanyBL bl;

    public TelerikMvc2UserInfoCompanyController()
    {
    bl = new AdminUserInfoCompanyBL(new AdminUserInfoCompanyXmlRepository());
    }

    public ActionResult Index()
    {
    List<UserInfoCompanyViewModel> userInfoCompanyViewModels = new List<UserInfoCompanyViewModel>();
    IEnumerable<UserInfoCompany> userInfoCompanys = bl.GetUserInfoCompanys();
    foreach (var userInfoCompany in userInfoCompanys)
    {
    userInfoCompanyViewModels.Add(new UserInfoCompanyViewModel()
    {
    UserInfoCompanyID = userInfoCompany.UserInfoCompanyID,
UserInfoCompanyEIN = userInfoCompany.UserInfoCompanyEIN,
UserInfoCompanyName = userInfoCompany.UserInfoCompanyName,
UserInfoCompanyAddress1 = userInfoCompany.UserInfoCompanyAddress1,
UserInfoCompanyAddress2 = userInfoCompany.UserInfoCompanyAddress2,
UserInfoCompanyCityStateZip = userInfoCompany.UserInfoCompanyCityStateZip,
UserInfoCompanyTelephone = userInfoCompany.UserInfoCompanyTelephone,
UserInfoCompanyEmailAddress = userInfoCompany.UserInfoCompanyEmailAddress,
UserCompanyWebsiteAddress = userInfoCompany.UserCompanyWebsiteAddress,
UserInfoCountriesID = userInfoCompany.UserInfoCountriesID,
UserInfoCompanyActiveYesNo = userInfoCompany.UserInfoCompanyActiveYesNo
    });
    }


    return View(userInfoCompanyViewModels);
    }

    // GET: UserInfoCompany/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoCompany userInfoCompany = bl.GetUserInfoCompanyById((int)id);
    if (userInfoCompany == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoCompanyViewModel userInfoCompanyViewModel = new UserInfoCompanyViewModel()
    {
    UserInfoCompanyID = userInfoCompany.UserInfoCompanyID,
UserInfoCompanyEIN = userInfoCompany.UserInfoCompanyEIN,
UserInfoCompanyName = userInfoCompany.UserInfoCompanyName,
UserInfoCompanyAddress1 = userInfoCompany.UserInfoCompanyAddress1,
UserInfoCompanyAddress2 = userInfoCompany.UserInfoCompanyAddress2,
UserInfoCompanyCityStateZip = userInfoCompany.UserInfoCompanyCityStateZip,
UserInfoCompanyTelephone = userInfoCompany.UserInfoCompanyTelephone,
UserInfoCompanyEmailAddress = userInfoCompany.UserInfoCompanyEmailAddress,
UserCompanyWebsiteAddress = userInfoCompany.UserCompanyWebsiteAddress,
UserInfoCountriesID = userInfoCompany.UserInfoCountriesID,
UserInfoCompanyActiveYesNo = userInfoCompany.UserInfoCompanyActiveYesNo
    };

    return View(userInfoCompanyViewModel);

    }


    // GET: UserInfoCompany/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: UserInfoCompany/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(UserInfoCompanyViewModel userInfoCompanyViewModel)
    {
    try
    {
    if (userInfoCompanyViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoCompany userInfoCompany = new UserInfoCompany()
    {
    UserInfoCompanyID = 1,
UserInfoCompanyEIN = userInfoCompanyViewModel.UserInfoCompanyEIN,
UserInfoCompanyName = userInfoCompanyViewModel.UserInfoCompanyName,
UserInfoCompanyAddress1 = userInfoCompanyViewModel.UserInfoCompanyAddress1,
UserInfoCompanyAddress2 = userInfoCompanyViewModel.UserInfoCompanyAddress2,
UserInfoCompanyCityStateZip = userInfoCompanyViewModel.UserInfoCompanyCityStateZip,
UserInfoCompanyTelephone = userInfoCompanyViewModel.UserInfoCompanyTelephone,
UserInfoCompanyEmailAddress = userInfoCompanyViewModel.UserInfoCompanyEmailAddress,
UserCompanyWebsiteAddress = userInfoCompanyViewModel.UserCompanyWebsiteAddress,
UserInfoCountriesID = userInfoCompanyViewModel.UserInfoCountriesID,
UserInfoCompanyActiveYesNo = userInfoCompanyViewModel.UserInfoCompanyActiveYesNo
    };

    if (bl.InsertUserInfoCompany(userInfoCompany))
    {
    if (userInfoCompany.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoCompany", new { id = userInfoCompany.UserInfoCompanyID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfoCompany.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(userInfoCompany));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoCompanyViewModel);
    }

    // GET: UserInfoCompany/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    UserInfoCompany userInfoCompany = bl.GetUserInfoCompanyById((int)id);
    if (userInfoCompany == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    UserInfoCompanyViewModel userInfoCompanyViewModel = new UserInfoCompanyViewModel()
    {
    UserInfoCompanyID = userInfoCompany.UserInfoCompanyID,
UserInfoCompanyEIN = userInfoCompany.UserInfoCompanyEIN,
UserInfoCompanyName = userInfoCompany.UserInfoCompanyName,
UserInfoCompanyAddress1 = userInfoCompany.UserInfoCompanyAddress1,
UserInfoCompanyAddress2 = userInfoCompany.UserInfoCompanyAddress2,
UserInfoCompanyCityStateZip = userInfoCompany.UserInfoCompanyCityStateZip,
UserInfoCompanyTelephone = userInfoCompany.UserInfoCompanyTelephone,
UserInfoCompanyEmailAddress = userInfoCompany.UserInfoCompanyEmailAddress,
UserCompanyWebsiteAddress = userInfoCompany.UserCompanyWebsiteAddress,
UserInfoCountriesID = userInfoCompany.UserInfoCountriesID,
UserInfoCompanyActiveYesNo = userInfoCompany.UserInfoCompanyActiveYesNo
    };

    return View(userInfoCompanyViewModel);

    }

    // POST: UserInfoCompany/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, UserInfoCompanyViewModel userInfoCompanyViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (userInfoCompanyViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    UserInfoCompany userInfoCompany = new UserInfoCompany()
    {
    UserInfoCompanyID = userInfoCompanyViewModel.UserInfoCompanyID,
UserInfoCompanyEIN = userInfoCompanyViewModel.UserInfoCompanyEIN,
UserInfoCompanyName = userInfoCompanyViewModel.UserInfoCompanyName,
UserInfoCompanyAddress1 = userInfoCompanyViewModel.UserInfoCompanyAddress1,
UserInfoCompanyAddress2 = userInfoCompanyViewModel.UserInfoCompanyAddress2,
UserInfoCompanyCityStateZip = userInfoCompanyViewModel.UserInfoCompanyCityStateZip,
UserInfoCompanyTelephone = userInfoCompanyViewModel.UserInfoCompanyTelephone,
UserInfoCompanyEmailAddress = userInfoCompanyViewModel.UserInfoCompanyEmailAddress,
UserCompanyWebsiteAddress = userInfoCompanyViewModel.UserCompanyWebsiteAddress,
UserInfoCountriesID = userInfoCompanyViewModel.UserInfoCountriesID,
UserInfoCompanyActiveYesNo = userInfoCompanyViewModel.UserInfoCompanyActiveYesNo
    };

    if (bl.UpdateUserInfoCompany(userInfoCompany))
    {
    if (userInfoCompany.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2UserInfoCompany", new { id = userInfoCompany.UserInfoCompanyID, area = "Admin" });
    }
    else
    {
    DisplayAlert(userInfoCompany.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(userInfoCompany));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(userInfoCompanyViewModel);
    }


    // POST: UserInfoCompany/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    UserInfoCompany userInfoCompany = bl.GetUserInfoCompanyById(id);
    if (userInfoCompany != null)
    {

    if (bl.DeleteUserInfoCompany(id, userInfoCompany))
    {
    if (userInfoCompany.ErrID != 0)
    {
    msg = userInfoCompany.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "UserInfoCompanyID cannot be zero.";
    }
    }
    else
    {
    msg = "UserInfoCompany is null.";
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

    protected string MsgText(UserInfoCompany userInfoCompany)
    {
    string msg = string.Empty;

    if (userInfoCompany != null)
    {

    Dictionary<string, string>
    isVal = bl.UserInfoCompanyIsValid(userInfoCompany);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "UserInfoCompany cannot be null.";
    }

    return msg;
    }

    }

  
    }
  