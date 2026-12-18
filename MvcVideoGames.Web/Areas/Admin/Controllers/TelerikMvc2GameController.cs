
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
    
    public class TelerikMvc2GameController : AdminBaseObjectController
    {
    // GET: Game
    private IGameBL bl;

    public TelerikMvc2GameController()
    {
    bl = new AdminGameBL(new AdminGameXmlRepository());
    }

    public ActionResult Index()
    {
    List<GameViewModel> gameViewModels = new List<GameViewModel>();
    IEnumerable<Game> games = bl.GetGames();
    foreach (var game in games)
    {
    gameViewModels.Add(new GameViewModel()
    {
    GameId = game.GameId,
Genre_id = game.Genre_id,
Game_name = game.Game_name,
GameActiveYesNo = game.GameActiveYesNo
    });
    }


    return View(gameViewModels);
    }

    // GET: Game/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Game game = bl.GetGameById((int)id);
    if (game == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GameViewModel gameViewModel = new GameViewModel()
    {
    GameId = game.GameId,
Genre_id = game.Genre_id,
Game_name = game.Game_name,
GameActiveYesNo = game.GameActiveYesNo
    };

    return View(gameViewModel);

    }


    // GET: Game/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Game/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GameViewModel gameViewModel)
    {
    try
    {
    if (gameViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Game game = new Game()
    {
    GameId = 1,
Genre_id = gameViewModel.Genre_id,
Game_name = gameViewModel.Game_name,
GameActiveYesNo = gameViewModel.GameActiveYesNo
    };

    if (bl.InsertGame(game))
    {
    if (game.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Game", new { id = game.GameId, area = "Admin" });
    }
    else
    {
    DisplayAlert(game.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(game));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(gameViewModel);
    }

    // GET: Game/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Game game = bl.GetGameById((int)id);
    if (game == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GameViewModel gameViewModel = new GameViewModel()
    {
    GameId = game.GameId,
Genre_id = game.Genre_id,
Game_name = game.Game_name,
GameActiveYesNo = game.GameActiveYesNo
    };

    return View(gameViewModel);

    }

    // POST: Game/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, GameViewModel gameViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (gameViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Game game = new Game()
    {
    GameId = gameViewModel.GameId,
Genre_id = gameViewModel.Genre_id,
Game_name = gameViewModel.Game_name,
GameActiveYesNo = gameViewModel.GameActiveYesNo
    };

    if (bl.UpdateGame(game))
    {
    if (game.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Game", new { id = game.GameId, area = "Admin" });
    }
    else
    {
    DisplayAlert(game.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(game));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(gameViewModel);
    }


    // POST: Game/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Game game = bl.GetGameById(id);
    if (game != null)
    {

    if (bl.DeleteGame(id, game))
    {
    if (game.ErrID != 0)
    {
    msg = game.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "GameId cannot be zero.";
    }
    }
    else
    {
    msg = "Game is null.";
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

    protected string MsgText(Game game)
    {
    string msg = string.Empty;

    if (game != null)
    {

    Dictionary<string, string>
    isVal = bl.GameIsValid(game);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Game cannot be null.";
    }

    return msg;
    }

    }

  
    }
  