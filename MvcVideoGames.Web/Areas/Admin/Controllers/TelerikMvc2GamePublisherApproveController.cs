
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
    
    public class TelerikMvc2GamePublisherApproveController : AdminBaseObjectController
    {
    // GET: GamePublisherApprove
    private IGamePublisherApproveBL bl;

    public TelerikMvc2GamePublisherApproveController()
    {
    bl = new AdminGamePublisherApproveBL(new AdminGamePublisherApproveXmlRepository());
    }

    public ActionResult Index()
    {
    List<GamePublisherApproveViewModel> gamePublisherApproveViewModels = new List<GamePublisherApproveViewModel>();
    IEnumerable<GamePublisherApprove> gamePublisherApproves = bl.GetGamePublisherApproves();
    foreach (var gamePublisherApprove in gamePublisherApproves)
    {
    gamePublisherApproveViewModels.Add(new GamePublisherApproveViewModel()
    {
    GamePublisherApproveID = gamePublisherApprove.GamePublisherApproveID,
GamePublisherId = gamePublisherApprove.GamePublisherId,
UserInfoID = gamePublisherApprove.UserInfoID,
UserInfoJobTitle = gamePublisherApprove.UserInfoJobTitle
    });
    }


    return View(gamePublisherApproveViewModels);
    }

    // GET: GamePublisherApprove/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePublisherApprove gamePublisherApprove = bl.GetGamePublisherApproveById((int)id);
    if (gamePublisherApprove == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePublisherApproveViewModel gamePublisherApproveViewModel = new GamePublisherApproveViewModel()
    {
    GamePublisherApproveID = gamePublisherApprove.GamePublisherApproveID,
GamePublisherId = gamePublisherApprove.GamePublisherId,
UserInfoID = gamePublisherApprove.UserInfoID,
UserInfoJobTitle = gamePublisherApprove.UserInfoJobTitle
    };

    return View(gamePublisherApproveViewModel);

    }


    // GET: GamePublisherApprove/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: GamePublisherApprove/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GamePublisherApproveViewModel gamePublisherApproveViewModel)
    {
    try
    {
    if (gamePublisherApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    GamePublisherApprove gamePublisherApprove = new GamePublisherApprove()
    {
    GamePublisherApproveID = 1,
GamePublisherId = gamePublisherApproveViewModel.GamePublisherId,
UserInfoID = gamePublisherApproveViewModel.UserInfoID,
UserInfoJobTitle = gamePublisherApproveViewModel.UserInfoJobTitle
    };

    if (bl.InsertGamePublisherApprove(gamePublisherApprove))
    {
    if (gamePublisherApprove.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePublisherApprove", new { id = gamePublisherApprove.GamePublisherApproveID, area = "Admin" });
    }
    else
    {
    DisplayAlert(gamePublisherApprove.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(gamePublisherApprove));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(gamePublisherApproveViewModel);
    }

    // GET: GamePublisherApprove/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePublisherApprove gamePublisherApprove = bl.GetGamePublisherApproveById((int)id);
    if (gamePublisherApprove == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePublisherApproveViewModel gamePublisherApproveViewModel = new GamePublisherApproveViewModel()
    {
    GamePublisherApproveID = gamePublisherApprove.GamePublisherApproveID,
GamePublisherId = gamePublisherApprove.GamePublisherId,
UserInfoID = gamePublisherApprove.UserInfoID,
UserInfoJobTitle = gamePublisherApprove.UserInfoJobTitle
    };

    return View(gamePublisherApproveViewModel);

    }

    // POST: GamePublisherApprove/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, GamePublisherApproveViewModel gamePublisherApproveViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (gamePublisherApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    GamePublisherApprove gamePublisherApprove = new GamePublisherApprove()
    {
    GamePublisherApproveID = gamePublisherApproveViewModel.GamePublisherApproveID,
GamePublisherId = gamePublisherApproveViewModel.GamePublisherId,
UserInfoID = gamePublisherApproveViewModel.UserInfoID,
UserInfoJobTitle = gamePublisherApproveViewModel.UserInfoJobTitle
    };

    if (bl.UpdateGamePublisherApprove(gamePublisherApprove))
    {
    if (gamePublisherApprove.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePublisherApprove", new { id = gamePublisherApprove.GamePublisherApproveID, area = "Admin" });
    }
    else
    {
    DisplayAlert(gamePublisherApprove.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(gamePublisherApprove));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(gamePublisherApproveViewModel);
    }


    // POST: GamePublisherApprove/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    GamePublisherApprove gamePublisherApprove = bl.GetGamePublisherApproveById(id);
    if (gamePublisherApprove != null)
    {

    if (bl.DeleteGamePublisherApprove(id, gamePublisherApprove))
    {
    if (gamePublisherApprove.ErrID != 0)
    {
    msg = gamePublisherApprove.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "GamePublisherApproveID cannot be zero.";
    }
    }
    else
    {
    msg = "GamePublisherApprove is null.";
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

    protected string MsgText(GamePublisherApprove gamePublisherApprove)
    {
    string msg = string.Empty;

    if (gamePublisherApprove != null)
    {

    Dictionary<string, string>
    isVal = bl.GamePublisherApproveIsValid(gamePublisherApprove);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "GamePublisherApprove cannot be null.";
    }

    return msg;
    }

    }

  
    }
  