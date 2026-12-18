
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
    
    public class TelerikMvcPublisherController : AdminBaseObjectController
    {
    private IPublisherBL bl;

    public TelerikMvcPublisherController()
    {
    bl = new AdminPublisherBL(new AdminPublisherXmlRepository());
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

    List<PublisherViewModel> publisherViewModels = new List<PublisherViewModel>();
    IEnumerable<Publisher> publishers = bl.GetPublishers();
    foreach (var publisher in publishers)
    {
    publisherViewModels.Add(new PublisherViewModel()
    {
    PublisherId = publisher.PublisherId,
Publisher_name = publisher.Publisher_name,
PublisherActiveYesNo = publisher.PublisherActiveYesNo
    });
    }
    return Json(publisherViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, PublisherViewModel publisherViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (publisherViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Publisher publisher = new Publisher()
    {
    PublisherId = 1,
Publisher_name = publisherViewModel.Publisher_name,
PublisherActiveYesNo = publisherViewModel.PublisherActiveYesNo
    };

    if (bl.InsertPublisher(publisher))
    {
    if (publisher.ErrID != 0)
    {
    DisplayAlert(publisher.ErrText);
    }
    else
    {
    publisherViewModel.PublisherId = publisher.PublisherId;
    }
    }
    else
    {
    DisplayAlert(MsgText(publisher));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { publisherViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, PublisherViewModel publisherViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (publisherViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Publisher publisher = new Publisher()
    {
    PublisherId = publisherViewModel.PublisherId,
Publisher_name = publisherViewModel.Publisher_name,
PublisherActiveYesNo = publisherViewModel.PublisherActiveYesNo
    };

    if (bl.UpdatePublisher(publisher))
    {
    if (publisher.ErrID != 0)
    {
    DisplayAlert(publisher.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(publisher));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { publisherViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, PublisherViewModel publisherViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (publisherViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Publisher publisher = bl.GetPublisherById(publisherViewModel.PublisherId);

    if (bl.DeletePublisher(publisher.PublisherId, publisher))
    {
    if (publisher.ErrID != 0)
    {
    DisplayAlert(publisher.ErrText);
    }
    }
    else
    {
    DisplayAlert("PublisherId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { publisherViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Publisher publisher)
    {
    string msg = string.Empty;

    if (publisher != null)
    {

    Dictionary<string, string>
    isVal = bl.PublisherIsValid(publisher);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Publisher cannot be null.";
    }

    return msg;
    }

    }
  
    }
  