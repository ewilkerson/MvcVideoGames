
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
    
    public class TelerikMvc2GamePublisherController : AdminBaseObjectController
    {
    // GET: GamePublisher
    private IGamePublisherBL bl;

    public TelerikMvc2GamePublisherController()
    {
    bl = new AdminGamePublisherBL(new AdminGamePublisherXmlRepository());
    }

    public ActionResult Index()
    {
    List<GamePublisherViewModel> gamePublisherViewModels = new List<GamePublisherViewModel>();
    IEnumerable<GamePublisher> gamePublishers = bl.GetGamePublishers();
    foreach (var gamePublisher in gamePublishers)
    {
    gamePublisherViewModels.Add(new GamePublisherViewModel()
    {
    GamePublisherId = gamePublisher.GamePublisherId,
GamePublisherUserInfoStatusID = gamePublisher.GamePublisherUserInfoStatusID,
GamePublisherUserInfoCompanyID = gamePublisher.GamePublisherUserInfoCompanyID,
GameId = gamePublisher.GameId,
PublisherId = gamePublisher.PublisherId,
GamePublisherActiveYesNo = gamePublisher.GamePublisherActiveYesNo
    });
    }


    return View(gamePublisherViewModels);
    }

    // GET: GamePublisher/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePublisher gamePublisher = bl.GetGamePublisherById((int)id);
    if (gamePublisher == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePublisherViewModel gamePublisherViewModel = new GamePublisherViewModel()
    {
    GamePublisherId = gamePublisher.GamePublisherId,
GamePublisherUserInfoStatusID = gamePublisher.GamePublisherUserInfoStatusID,
GamePublisherUserInfoCompanyID = gamePublisher.GamePublisherUserInfoCompanyID,
GameId = gamePublisher.GameId,
PublisherId = gamePublisher.PublisherId,
GamePublisherActiveYesNo = gamePublisher.GamePublisherActiveYesNo
    };

    return View(gamePublisherViewModel);

    }


    // GET: GamePublisher/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: GamePublisher/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GamePublisherViewModel gamePublisherViewModel)
    {
    try
    {
    if (gamePublisherViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    GamePublisher gamePublisher = new GamePublisher()
    {
    GamePublisherId = 1,
GamePublisherUserInfoStatusID = gamePublisherViewModel.GamePublisherUserInfoStatusID,
GamePublisherUserInfoCompanyID = gamePublisherViewModel.GamePublisherUserInfoCompanyID,
GameId = gamePublisherViewModel.GameId,
PublisherId = gamePublisherViewModel.PublisherId,
GamePublisherActiveYesNo = gamePublisherViewModel.GamePublisherActiveYesNo
    };

    if (bl.InsertGamePublisher(gamePublisher))
    {
    if (gamePublisher.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePublisher", new { id = gamePublisher.GamePublisherId, area = "Admin" });
    }
    else
    {
    DisplayAlert(gamePublisher.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(gamePublisher));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(gamePublisherViewModel);
    }

    // GET: GamePublisher/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePublisher gamePublisher = bl.GetGamePublisherById((int)id);
    if (gamePublisher == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePublisherViewModel gamePublisherViewModel = new GamePublisherViewModel()
    {
    GamePublisherId = gamePublisher.GamePublisherId,
GamePublisherUserInfoStatusID = gamePublisher.GamePublisherUserInfoStatusID,
GamePublisherUserInfoCompanyID = gamePublisher.GamePublisherUserInfoCompanyID,
GameId = gamePublisher.GameId,
PublisherId = gamePublisher.PublisherId,
GamePublisherActiveYesNo = gamePublisher.GamePublisherActiveYesNo
    };

    return View(gamePublisherViewModel);

    }

    // POST: GamePublisher/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, GamePublisherViewModel gamePublisherViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (gamePublisherViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    GamePublisher gamePublisher = new GamePublisher()
    {
    GamePublisherId = gamePublisherViewModel.GamePublisherId,
GamePublisherUserInfoStatusID = gamePublisherViewModel.GamePublisherUserInfoStatusID,
GamePublisherUserInfoCompanyID = gamePublisherViewModel.GamePublisherUserInfoCompanyID,
GameId = gamePublisherViewModel.GameId,
PublisherId = gamePublisherViewModel.PublisherId,
GamePublisherActiveYesNo = gamePublisherViewModel.GamePublisherActiveYesNo
    };

    if (bl.UpdateGamePublisher(gamePublisher))
    {
    if (gamePublisher.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePublisher", new { id = gamePublisher.GamePublisherId, area = "Admin" });
    }
    else
    {
    DisplayAlert(gamePublisher.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(gamePublisher));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(gamePublisherViewModel);
    }


    // POST: GamePublisher/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    GamePublisher gamePublisher = bl.GetGamePublisherById(id);
    if (gamePublisher != null)
    {

    if (bl.DeleteGamePublisher(id, gamePublisher))
    {
    if (gamePublisher.ErrID != 0)
    {
    msg = gamePublisher.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "GamePublisherId cannot be zero.";
    }
    }
    else
    {
    msg = "GamePublisher is null.";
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

    protected string MsgText(GamePublisher gamePublisher)
    {
    string msg = string.Empty;

    if (gamePublisher != null)
    {

    Dictionary<string, string>
    isVal = bl.GamePublisherIsValid(gamePublisher);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "GamePublisher cannot be null.";
    }

    return msg;
    }

    }

  
    }
  