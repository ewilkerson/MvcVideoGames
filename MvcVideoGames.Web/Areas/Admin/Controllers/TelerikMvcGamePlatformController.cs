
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
    
    public class TelerikMvcGamePlatformController : AdminBaseObjectController
    {
    private IGamePlatformBL bl;

    public TelerikMvcGamePlatformController()
    {
    bl = new AdminGamePlatformBL(new AdminGamePlatformXmlRepository());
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

    List<GamePlatformViewModel> gamePlatformViewModels = new List<GamePlatformViewModel>();
    IEnumerable<GamePlatform> gamePlatforms = bl.GetGamePlatforms();
    foreach (var gamePlatform in gamePlatforms)
    {
    gamePlatformViewModels.Add(new GamePlatformViewModel()
    {
    GamePlatformId = gamePlatform.GamePlatformId,
Game_publisher_id = gamePlatform.Game_publisher_id,
Platform_id = gamePlatform.Platform_id,
Release_year = gamePlatform.Release_year,
GamePlatformActiveYesNo = gamePlatform.GamePlatformActiveYesNo
    });
    }
    return Json(gamePlatformViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, GamePlatformViewModel gamePlatformViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePlatformViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    GamePlatform gamePlatform = new GamePlatform()
    {
    GamePlatformId = 1,
Game_publisher_id = gamePlatformViewModel.Game_publisher_id,
Platform_id = gamePlatformViewModel.Platform_id,
Release_year = gamePlatformViewModel.Release_year,
GamePlatformActiveYesNo = gamePlatformViewModel.GamePlatformActiveYesNo
    };

    if (bl.InsertGamePlatform(gamePlatform))
    {
    if (gamePlatform.ErrID != 0)
    {
    DisplayAlert(gamePlatform.ErrText);
    }
    else
    {
    gamePlatformViewModel.GamePlatformId = gamePlatform.GamePlatformId;
    }
    }
    else
    {
    DisplayAlert(MsgText(gamePlatform));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePlatformViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, GamePlatformViewModel gamePlatformViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePlatformViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    GamePlatform gamePlatform = new GamePlatform()
    {
    GamePlatformId = gamePlatformViewModel.GamePlatformId,
Game_publisher_id = gamePlatformViewModel.Game_publisher_id,
Platform_id = gamePlatformViewModel.Platform_id,
Release_year = gamePlatformViewModel.Release_year,
GamePlatformActiveYesNo = gamePlatformViewModel.GamePlatformActiveYesNo
    };

    if (bl.UpdateGamePlatform(gamePlatform))
    {
    if (gamePlatform.ErrID != 0)
    {
    DisplayAlert(gamePlatform.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(gamePlatform));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePlatformViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, GamePlatformViewModel gamePlatformViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePlatformViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    GamePlatform gamePlatform = bl.GetGamePlatformById(gamePlatformViewModel.GamePlatformId);

    if (bl.DeleteGamePlatform(gamePlatform.GamePlatformId, gamePlatform))
    {
    if (gamePlatform.ErrID != 0)
    {
    DisplayAlert(gamePlatform.ErrText);
    }
    }
    else
    {
    DisplayAlert("GamePlatformId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePlatformViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(GamePlatform gamePlatform)
    {
    string msg = string.Empty;

    if (gamePlatform != null)
    {

    Dictionary<string, string>
    isVal = bl.GamePlatformIsValid(gamePlatform);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "GamePlatform cannot be null.";
    }

    return msg;
    }

    }
  
    }
  