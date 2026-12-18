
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
    
    public class TelerikMvc2GamePlatformController : AdminBaseObjectController
    {
    // GET: GamePlatform
    private IGamePlatformBL bl;

    public TelerikMvc2GamePlatformController()
    {
    bl = new AdminGamePlatformBL(new AdminGamePlatformXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(gamePlatformViewModels);
    }

    // GET: GamePlatform/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePlatform gamePlatform = bl.GetGamePlatformById((int)id);
    if (gamePlatform == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePlatformViewModel gamePlatformViewModel = new GamePlatformViewModel()
    {
    GamePlatformId = gamePlatform.GamePlatformId,
Game_publisher_id = gamePlatform.Game_publisher_id,
Platform_id = gamePlatform.Platform_id,
Release_year = gamePlatform.Release_year,
GamePlatformActiveYesNo = gamePlatform.GamePlatformActiveYesNo
    };

    return View(gamePlatformViewModel);

    }


    // GET: GamePlatform/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: GamePlatform/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GamePlatformViewModel gamePlatformViewModel)
    {
    try
    {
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
    if (gamePlatform.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePlatform", new { id = gamePlatform.GamePlatformId, area = "Admin" });
    }
    else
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
    return View(gamePlatformViewModel);
    }

    // GET: GamePlatform/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    GamePlatform gamePlatform = bl.GetGamePlatformById((int)id);
    if (gamePlatform == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GamePlatformViewModel gamePlatformViewModel = new GamePlatformViewModel()
    {
    GamePlatformId = gamePlatform.GamePlatformId,
Game_publisher_id = gamePlatform.Game_publisher_id,
Platform_id = gamePlatform.Platform_id,
Release_year = gamePlatform.Release_year,
GamePlatformActiveYesNo = gamePlatform.GamePlatformActiveYesNo
    };

    return View(gamePlatformViewModel);

    }

    // POST: GamePlatform/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, GamePlatformViewModel gamePlatformViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (gamePlatform.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2GamePlatform", new { id = gamePlatform.GamePlatformId, area = "Admin" });
    }
    else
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
    return View(gamePlatformViewModel);
    }


    // POST: GamePlatform/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    GamePlatform gamePlatform = bl.GetGamePlatformById(id);
    if (gamePlatform != null)
    {

    if (bl.DeleteGamePlatform(id, gamePlatform))
    {
    if (gamePlatform.ErrID != 0)
    {
    msg = gamePlatform.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "GamePlatformId cannot be zero.";
    }
    }
    else
    {
    msg = "GamePlatform is null.";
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
  