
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
    
    public class TelerikMvcGamePublisherLogController : AdminBaseObjectController
    {
    private IGamePublisherLogBL bl;

    public TelerikMvcGamePublisherLogController()
    {
    bl = new AdminGamePublisherLogBL(new AdminGamePublisherLogXmlRepository());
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

    List<GamePublisherLogViewModel> gamePublisherLogViewModels = new List<GamePublisherLogViewModel>();
    IEnumerable<GamePublisherLog> gamePublisherLogs = bl.GetGamePublisherLogs();
    foreach (var gamePublisherLog in gamePublisherLogs)
    {
    gamePublisherLogViewModels.Add(new GamePublisherLogViewModel()
    {
    GamePublisherLogID = gamePublisherLog.GamePublisherLogID,
GamePublisherId = gamePublisherLog.GamePublisherId,
LogMessage = gamePublisherLog.LogMessage
    });
    }
    return Json(gamePublisherLogViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, GamePublisherLogViewModel gamePublisherLogViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePublisherLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    GamePublisherLog gamePublisherLog = new GamePublisherLog()
    {
    GamePublisherLogID = 1,
GamePublisherId = gamePublisherLogViewModel.GamePublisherId,
LogMessage = gamePublisherLogViewModel.LogMessage
    };

    if (bl.InsertGamePublisherLog(gamePublisherLog))
    {
    if (gamePublisherLog.ErrID != 0)
    {
    DisplayAlert(gamePublisherLog.ErrText);
    }
    else
    {
    gamePublisherLogViewModel.GamePublisherLogID = gamePublisherLog.GamePublisherLogID;
    }
    }
    else
    {
    DisplayAlert(MsgText(gamePublisherLog));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePublisherLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, GamePublisherLogViewModel gamePublisherLogViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePublisherLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    GamePublisherLog gamePublisherLog = new GamePublisherLog()
    {
    GamePublisherLogID = gamePublisherLogViewModel.GamePublisherLogID,
GamePublisherId = gamePublisherLogViewModel.GamePublisherId,
LogMessage = gamePublisherLogViewModel.LogMessage
    };

    if (bl.UpdateGamePublisherLog(gamePublisherLog))
    {
    if (gamePublisherLog.ErrID != 0)
    {
    DisplayAlert(gamePublisherLog.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(gamePublisherLog));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePublisherLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, GamePublisherLogViewModel gamePublisherLogViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePublisherLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    GamePublisherLog gamePublisherLog = bl.GetGamePublisherLogById(gamePublisherLogViewModel.GamePublisherLogID);

    if (bl.DeleteGamePublisherLog(gamePublisherLog.GamePublisherLogID, gamePublisherLog))
    {
    if (gamePublisherLog.ErrID != 0)
    {
    DisplayAlert(gamePublisherLog.ErrText);
    }
    }
    else
    {
    DisplayAlert("GamePublisherLogID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePublisherLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(GamePublisherLog gamePublisherLog)
    {
    string msg = string.Empty;

    if (gamePublisherLog != null)
    {

    Dictionary<string, string>
    isVal = bl.GamePublisherLogIsValid(gamePublisherLog);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "GamePublisherLog cannot be null.";
    }

    return msg;
    }

    }
  
    }
  