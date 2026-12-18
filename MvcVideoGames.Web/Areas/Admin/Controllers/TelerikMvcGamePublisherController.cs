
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
    
    public class TelerikMvcGamePublisherController : AdminBaseObjectController
    {
    private IGamePublisherBL bl;

    public TelerikMvcGamePublisherController()
    {
    bl = new AdminGamePublisherBL(new AdminGamePublisherXmlRepository());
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
    return Json(gamePublisherViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, GamePublisherViewModel gamePublisherViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (gamePublisher.ErrID != 0)
    {
    DisplayAlert(gamePublisher.ErrText);
    }
    else
    {
    gamePublisherViewModel.GamePublisherId = gamePublisher.GamePublisherId;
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

    return Json(new[] { gamePublisherViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, GamePublisherViewModel gamePublisherViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (gamePublisher.ErrID != 0)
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

    return Json(new[] { gamePublisherViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, GamePublisherViewModel gamePublisherViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePublisherViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    GamePublisher gamePublisher = bl.GetGamePublisherById(gamePublisherViewModel.GamePublisherId);

    if (bl.DeleteGamePublisher(gamePublisher.GamePublisherId, gamePublisher))
    {
    if (gamePublisher.ErrID != 0)
    {
    DisplayAlert(gamePublisher.ErrText);
    }
    }
    else
    {
    DisplayAlert("GamePublisherId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePublisherViewModel }.ToDataSourceResult(request, ModelState));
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
  