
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
    
    public class TelerikMvc2RegionSalesController : AdminBaseObjectController
    {
    // GET: RegionSales
    private IRegionSalesBL bl;

    public TelerikMvc2RegionSalesController()
    {
    bl = new AdminRegionSalesBL(new AdminRegionSalesXmlRepository());
    }

    public ActionResult Index()
    {
    List<RegionSalesViewModel> regionSalesViewModels = new List<RegionSalesViewModel>();
    IEnumerable<RegionSales> regionSaless = bl.GetRegionSaless();
    foreach (var regionSales in regionSaless)
    {
    regionSalesViewModels.Add(new RegionSalesViewModel()
    {
    RegionSalesId = regionSales.RegionSalesId,
Region_id = regionSales.Region_id,
Game_platform_id = regionSales.Game_platform_id,
Num_sales = regionSales.Num_sales,
RegionSalesActiveYesNo = regionSales.RegionSalesActiveYesNo
    });
    }


    return View(regionSalesViewModels);
    }

    // GET: RegionSales/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    RegionSales regionSales = bl.GetRegionSalesById((int)id);
    if (regionSales == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RegionSalesViewModel regionSalesViewModel = new RegionSalesViewModel()
    {
    RegionSalesId = regionSales.RegionSalesId,
Region_id = regionSales.Region_id,
Game_platform_id = regionSales.Game_platform_id,
Num_sales = regionSales.Num_sales,
RegionSalesActiveYesNo = regionSales.RegionSalesActiveYesNo
    };

    return View(regionSalesViewModel);

    }


    // GET: RegionSales/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: RegionSales/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(RegionSalesViewModel regionSalesViewModel)
    {
    try
    {
    if (regionSalesViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    RegionSales regionSales = new RegionSales()
    {
    RegionSalesId = 1,
Region_id = regionSalesViewModel.Region_id,
Game_platform_id = regionSalesViewModel.Game_platform_id,
Num_sales = regionSalesViewModel.Num_sales,
RegionSalesActiveYesNo = regionSalesViewModel.RegionSalesActiveYesNo
    };

    if (bl.InsertRegionSales(regionSales))
    {
    if (regionSales.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2RegionSales", new { id = regionSales.RegionSalesId, area = "Admin" });
    }
    else
    {
    DisplayAlert(regionSales.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(regionSales));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(regionSalesViewModel);
    }

    // GET: RegionSales/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    RegionSales regionSales = bl.GetRegionSalesById((int)id);
    if (regionSales == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RegionSalesViewModel regionSalesViewModel = new RegionSalesViewModel()
    {
    RegionSalesId = regionSales.RegionSalesId,
Region_id = regionSales.Region_id,
Game_platform_id = regionSales.Game_platform_id,
Num_sales = regionSales.Num_sales,
RegionSalesActiveYesNo = regionSales.RegionSalesActiveYesNo
    };

    return View(regionSalesViewModel);

    }

    // POST: RegionSales/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, RegionSalesViewModel regionSalesViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (regionSalesViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    RegionSales regionSales = new RegionSales()
    {
    RegionSalesId = regionSalesViewModel.RegionSalesId,
Region_id = regionSalesViewModel.Region_id,
Game_platform_id = regionSalesViewModel.Game_platform_id,
Num_sales = regionSalesViewModel.Num_sales,
RegionSalesActiveYesNo = regionSalesViewModel.RegionSalesActiveYesNo
    };

    if (bl.UpdateRegionSales(regionSales))
    {
    if (regionSales.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2RegionSales", new { id = regionSales.RegionSalesId, area = "Admin" });
    }
    else
    {
    DisplayAlert(regionSales.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(regionSales));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(regionSalesViewModel);
    }


    // POST: RegionSales/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    RegionSales regionSales = bl.GetRegionSalesById(id);
    if (regionSales != null)
    {

    if (bl.DeleteRegionSales(id, regionSales))
    {
    if (regionSales.ErrID != 0)
    {
    msg = regionSales.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "RegionSalesId cannot be zero.";
    }
    }
    else
    {
    msg = "RegionSales is null.";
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

    protected string MsgText(RegionSales regionSales)
    {
    string msg = string.Empty;

    if (regionSales != null)
    {

    Dictionary<string, string>
    isVal = bl.RegionSalesIsValid(regionSales);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "RegionSales cannot be null.";
    }

    return msg;
    }

    }

  
    }
  