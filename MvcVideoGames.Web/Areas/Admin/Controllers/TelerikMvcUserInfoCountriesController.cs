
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
    
    public class TelerikMvcUserInfoCountriesController : AdminBaseObjectController
    {
    private IUserInfoCountriesBL bl;

    public TelerikMvcUserInfoCountriesController()
    {
    bl = new AdminUserInfoCountriesBL(new AdminUserInfoCountriesXmlRepository());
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
    return Json(userInfoCountriesViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, UserInfoCountriesViewModel userInfoCountriesViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (userInfoCountries.ErrID != 0)
    {
    DisplayAlert(userInfoCountries.ErrText);
    }
    else
    {
    userInfoCountriesViewModel.UserInfoCountriesID = userInfoCountries.UserInfoCountriesID;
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

    return Json(new[] { userInfoCountriesViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, UserInfoCountriesViewModel userInfoCountriesViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (userInfoCountries.ErrID != 0)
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

    return Json(new[] { userInfoCountriesViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, UserInfoCountriesViewModel userInfoCountriesViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (userInfoCountriesViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    UserInfoCountries userInfoCountries = bl.GetUserInfoCountriesById(userInfoCountriesViewModel.UserInfoCountriesID);

    if (bl.DeleteUserInfoCountries(userInfoCountries.UserInfoCountriesID, userInfoCountries))
    {
    if (userInfoCountries.ErrID != 0)
    {
    DisplayAlert(userInfoCountries.ErrText);
    }
    }
    else
    {
    DisplayAlert("UserInfoCountriesID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { userInfoCountriesViewModel }.ToDataSourceResult(request, ModelState));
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
  