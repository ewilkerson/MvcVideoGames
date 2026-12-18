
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
    
    public class TelerikMvcUserInfoCompanyController : AdminBaseObjectController
    {
    private IUserInfoCompanyBL bl;

    public TelerikMvcUserInfoCompanyController()
    {
    bl = new AdminUserInfoCompanyBL(new AdminUserInfoCompanyXmlRepository());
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
    return Json(userInfoCompanyViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, UserInfoCompanyViewModel userInfoCompanyViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (userInfoCompany.ErrID != 0)
    {
    DisplayAlert(userInfoCompany.ErrText);
    }
    else
    {
    userInfoCompanyViewModel.UserInfoCompanyID = userInfoCompany.UserInfoCompanyID;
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

    return Json(new[] { userInfoCompanyViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, UserInfoCompanyViewModel userInfoCompanyViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (userInfoCompany.ErrID != 0)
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

    return Json(new[] { userInfoCompanyViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, UserInfoCompanyViewModel userInfoCompanyViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoCompanyViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoCompany userInfoCompany = bl.GetUserInfoCompanyById(userInfoCompanyViewModel.UserInfoCompanyID);

    if (bl.DeleteUserInfoCompany(userInfoCompany.UserInfoCompanyID, userInfoCompany))
    {
    if (userInfoCompany.ErrID != 0)
    {
    DisplayAlert(userInfoCompany.ErrText);
    }
    }
    else
    {
    DisplayAlert("UserInfoCompanyID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoCompanyViewModel }.ToDataSourceResult(request, ModelState));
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
  