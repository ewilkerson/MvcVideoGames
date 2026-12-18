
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
    
    public class TelerikMvcRegionSalesController : AdminBaseObjectController
    {
    private IRegionSalesBL bl;

    public TelerikMvcRegionSalesController()
    {
    bl = new AdminRegionSalesBL(new AdminRegionSalesXmlRepository());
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
    return Json(regionSalesViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, RegionSalesViewModel regionSalesViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (regionSales.ErrID != 0)
    {
    DisplayAlert(regionSales.ErrText);
    }
    else
    {
    regionSalesViewModel.RegionSalesId = regionSales.RegionSalesId;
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

    return Json(new[] { regionSalesViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, RegionSalesViewModel regionSalesViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (regionSales.ErrID != 0)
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

    return Json(new[] { regionSalesViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, RegionSalesViewModel regionSalesViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (regionSalesViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    RegionSales regionSales = bl.GetRegionSalesById(regionSalesViewModel.RegionSalesId);

    if (bl.DeleteRegionSales(regionSales.RegionSalesId, regionSales))
    {
    if (regionSales.ErrID != 0)
    {
    DisplayAlert(regionSales.ErrText);
    }
    }
    else
    {
    DisplayAlert("RegionSalesId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { regionSalesViewModel }.ToDataSourceResult(request, ModelState));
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
  