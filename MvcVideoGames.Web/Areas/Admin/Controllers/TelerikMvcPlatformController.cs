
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
    
    public class TelerikMvcPlatformController : AdminBaseObjectController
    {
    private IPlatformBL bl;

    public TelerikMvcPlatformController()
    {
    bl = new AdminPlatformBL(new AdminPlatformXmlRepository());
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

    List<PlatformViewModel> platformViewModels = new List<PlatformViewModel>();
    IEnumerable<Platform> platforms = bl.GetPlatforms();
    foreach (var platform in platforms)
    {
    platformViewModels.Add(new PlatformViewModel()
    {
    PlatformId = platform.PlatformId,
Platform_name = platform.Platform_name,
PlatformActiveYesNo = platform.PlatformActiveYesNo
    });
    }
    return Json(platformViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, PlatformViewModel platformViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (platformViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Platform platform = new Platform()
    {
    PlatformId = 1,
Platform_name = platformViewModel.Platform_name,
PlatformActiveYesNo = platformViewModel.PlatformActiveYesNo
    };

    if (bl.InsertPlatform(platform))
    {
    if (platform.ErrID != 0)
    {
    DisplayAlert(platform.ErrText);
    }
    else
    {
    platformViewModel.PlatformId = platform.PlatformId;
    }
    }
    else
    {
    DisplayAlert(MsgText(platform));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { platformViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, PlatformViewModel platformViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (platformViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Platform platform = new Platform()
    {
    PlatformId = platformViewModel.PlatformId,
Platform_name = platformViewModel.Platform_name,
PlatformActiveYesNo = platformViewModel.PlatformActiveYesNo
    };

    if (bl.UpdatePlatform(platform))
    {
    if (platform.ErrID != 0)
    {
    DisplayAlert(platform.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(platform));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { platformViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, PlatformViewModel platformViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (platformViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Platform platform = bl.GetPlatformById(platformViewModel.PlatformId);

    if (bl.DeletePlatform(platform.PlatformId, platform))
    {
    if (platform.ErrID != 0)
    {
    DisplayAlert(platform.ErrText);
    }
    }
    else
    {
    DisplayAlert("PlatformId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { platformViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Platform platform)
    {
    string msg = string.Empty;

    if (platform != null)
    {

    Dictionary<string, string>
    isVal = bl.PlatformIsValid(platform);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Platform cannot be null.";
    }

    return msg;
    }

    }
  
    }
  