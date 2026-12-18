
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
    
    public class TelerikMvc2PublisherController : AdminBaseObjectController
    {
    // GET: Publisher
    private IPublisherBL bl;

    public TelerikMvc2PublisherController()
    {
    bl = new AdminPublisherBL(new AdminPublisherXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(publisherViewModels);
    }

    // GET: Publisher/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Publisher publisher = bl.GetPublisherById((int)id);
    if (publisher == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    PublisherViewModel publisherViewModel = new PublisherViewModel()
    {
    PublisherId = publisher.PublisherId,
Publisher_name = publisher.Publisher_name,
PublisherActiveYesNo = publisher.PublisherActiveYesNo
    };

    return View(publisherViewModel);

    }


    // GET: Publisher/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Publisher/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(PublisherViewModel publisherViewModel)
    {
    try
    {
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
    if (publisher.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Publisher", new { id = publisher.PublisherId, area = "Admin" });
    }
    else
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
    return View(publisherViewModel);
    }

    // GET: Publisher/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Publisher publisher = bl.GetPublisherById((int)id);
    if (publisher == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    PublisherViewModel publisherViewModel = new PublisherViewModel()
    {
    PublisherId = publisher.PublisherId,
Publisher_name = publisher.Publisher_name,
PublisherActiveYesNo = publisher.PublisherActiveYesNo
    };

    return View(publisherViewModel);

    }

    // POST: Publisher/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, PublisherViewModel publisherViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (publisher.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Publisher", new { id = publisher.PublisherId, area = "Admin" });
    }
    else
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
    return View(publisherViewModel);
    }


    // POST: Publisher/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Publisher publisher = bl.GetPublisherById(id);
    if (publisher != null)
    {

    if (bl.DeletePublisher(id, publisher))
    {
    if (publisher.ErrID != 0)
    {
    msg = publisher.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "PublisherId cannot be zero.";
    }
    }
    else
    {
    msg = "Publisher is null.";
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
  