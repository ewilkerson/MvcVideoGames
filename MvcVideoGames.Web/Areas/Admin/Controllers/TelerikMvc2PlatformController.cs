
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
    
    public class TelerikMvc2PlatformController : AdminBaseObjectController
    {
    // GET: Platform
    private IPlatformBL bl;

    public TelerikMvc2PlatformController()
    {
    bl = new AdminPlatformBL(new AdminPlatformXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(platformViewModels);
    }

    // GET: Platform/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Platform platform = bl.GetPlatformById((int)id);
    if (platform == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    PlatformViewModel platformViewModel = new PlatformViewModel()
    {
    PlatformId = platform.PlatformId,
Platform_name = platform.Platform_name,
PlatformActiveYesNo = platform.PlatformActiveYesNo
    };

    return View(platformViewModel);

    }


    // GET: Platform/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Platform/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(PlatformViewModel platformViewModel)
    {
    try
    {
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
    if (platform.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Platform", new { id = platform.PlatformId, area = "Admin" });
    }
    else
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
    return View(platformViewModel);
    }

    // GET: Platform/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Platform platform = bl.GetPlatformById((int)id);
    if (platform == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    PlatformViewModel platformViewModel = new PlatformViewModel()
    {
    PlatformId = platform.PlatformId,
Platform_name = platform.Platform_name,
PlatformActiveYesNo = platform.PlatformActiveYesNo
    };

    return View(platformViewModel);

    }

    // POST: Platform/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, PlatformViewModel platformViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (platform.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Platform", new { id = platform.PlatformId, area = "Admin" });
    }
    else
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
    return View(platformViewModel);
    }


    // POST: Platform/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Platform platform = bl.GetPlatformById(id);
    if (platform != null)
    {

    if (bl.DeletePlatform(id, platform))
    {
    if (platform.ErrID != 0)
    {
    msg = platform.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "PlatformId cannot be zero.";
    }
    }
    else
    {
    msg = "Platform is null.";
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
  