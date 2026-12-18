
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
    
    public class TelerikMvc2GamePublisherLogController : AdminBaseObjectController
    {
    // GET: GamePublisherLog
    private IGamePublisherLogBL bl;

    public TelerikMvc2GamePublisherLogController()
    {
    bl = new AdminGamePublisherLogBL(new AdminGamePublisherLogXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(gamePublisherLogViewModels);
    }

    // GET: GamePublisherLog/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePublisherLog gamePublisherLog = bl.GetGamePublisherLogById((int)id);
    if (gamePublisherLog == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePublisherLogViewModel gamePublisherLogViewModel = new GamePublisherLogViewModel()
    {
    GamePublisherLogID = gamePublisherLog.GamePublisherLogID,
GamePublisherId = gamePublisherLog.GamePublisherId,
LogMessage = gamePublisherLog.LogMessage
    };

    return View(gamePublisherLogViewModel);

    }


    // GET: GamePublisherLog/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: GamePublisherLog/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GamePublisherLogViewModel gamePublisherLogViewModel)
    {
    try
    {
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
    if (gamePublisherLog.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePublisherLog", new { id = gamePublisherLog.GamePublisherLogID, area = "Admin" });
    }
    else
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
    return View(gamePublisherLogViewModel);
    }

    // GET: GamePublisherLog/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePublisherLog gamePublisherLog = bl.GetGamePublisherLogById((int)id);
    if (gamePublisherLog == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePublisherLogViewModel gamePublisherLogViewModel = new GamePublisherLogViewModel()
    {
    GamePublisherLogID = gamePublisherLog.GamePublisherLogID,
GamePublisherId = gamePublisherLog.GamePublisherId,
LogMessage = gamePublisherLog.LogMessage
    };

    return View(gamePublisherLogViewModel);

    }

    // POST: GamePublisherLog/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, GamePublisherLogViewModel gamePublisherLogViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (gamePublisherLog.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePublisherLog", new { id = gamePublisherLog.GamePublisherLogID, area = "Admin" });
    }
    else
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
    return View(gamePublisherLogViewModel);
    }


    // POST: GamePublisherLog/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    GamePublisherLog gamePublisherLog = bl.GetGamePublisherLogById(id);
    if (gamePublisherLog != null)
    {

    if (bl.DeleteGamePublisherLog(id, gamePublisherLog))
    {
    if (gamePublisherLog.ErrID != 0)
    {
    msg = gamePublisherLog.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "GamePublisherLogID cannot be zero.";
    }
    }
    else
    {
    msg = "GamePublisherLog is null.";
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
  