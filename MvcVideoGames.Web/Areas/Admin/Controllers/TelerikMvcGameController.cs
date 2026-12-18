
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
    
    public class TelerikMvcGameController : AdminBaseObjectController
    {
    private IGameBL bl;

    public TelerikMvcGameController()
    {
    bl = new AdminGameBL(new AdminGameXmlRepository());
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
    return Json(gameViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, GameViewModel gameViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (game.ErrID != 0)
    {
    DisplayAlert(game.ErrText);
    }
    else
    {
    gameViewModel.GameId = game.GameId;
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

    return Json(new[] { gameViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, GameViewModel gameViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (game.ErrID != 0)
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

    return Json(new[] { gameViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, GameViewModel gameViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gameViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Game game = bl.GetGameById(gameViewModel.GameId);

    if (bl.DeleteGame(game.GameId, game))
    {
    if (game.ErrID != 0)
    {
    DisplayAlert(game.ErrText);
    }
    }
    else
    {
    DisplayAlert("GameId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gameViewModel }.ToDataSourceResult(request, ModelState));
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
  