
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
    
    public class TelerikMvcGamePublisherApproveController : AdminBaseObjectController
    {
    private IGamePublisherApproveBL bl;

    public TelerikMvcGamePublisherApproveController()
    {
    bl = new AdminGamePublisherApproveBL(new AdminGamePublisherApproveXmlRepository());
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
    return Json(gamePublisherApproveViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, GamePublisherApproveViewModel gamePublisherApproveViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (gamePublisherApprove.ErrID != 0)
    {
    DisplayAlert(gamePublisherApprove.ErrText);
    }
    else
    {
    gamePublisherApproveViewModel.GamePublisherApproveID = gamePublisherApprove.GamePublisherApproveID;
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

    return Json(new[] { gamePublisherApproveViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, GamePublisherApproveViewModel gamePublisherApproveViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (gamePublisherApprove.ErrID != 0)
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

    return Json(new[] { gamePublisherApproveViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, GamePublisherApproveViewModel gamePublisherApproveViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (gamePublisherApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    GamePublisherApprove gamePublisherApprove = bl.GetGamePublisherApproveById(gamePublisherApproveViewModel.GamePublisherApproveID);

    if (bl.DeleteGamePublisherApprove(gamePublisherApprove.GamePublisherApproveID, gamePublisherApprove))
    {
    if (gamePublisherApprove.ErrID != 0)
    {
    DisplayAlert(gamePublisherApprove.ErrText);
    }
    }
    else
    {
    DisplayAlert("GamePublisherApproveID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { gamePublisherApproveViewModel }.ToDataSourceResult(request, ModelState));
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
  