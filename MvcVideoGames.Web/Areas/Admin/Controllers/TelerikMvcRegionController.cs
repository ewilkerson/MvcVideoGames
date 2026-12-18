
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
    
    public class TelerikMvcRegionController : AdminBaseObjectController
    {
    private IRegionBL bl;

    public TelerikMvcRegionController()
    {
    bl = new AdminRegionBL(new AdminRegionXmlRepository());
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

    List<RegionViewModel> regionViewModels = new List<RegionViewModel>();
    IEnumerable<Region> regions = bl.GetRegions();
    foreach (var region in regions)
    {
    regionViewModels.Add(new RegionViewModel()
    {
    RegionId = region.RegionId,
Region_name = region.Region_name,
RegionActiveYesNo = region.RegionActiveYesNo
    });
    }
    return Json(regionViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, RegionViewModel regionViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (regionViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Region region = new Region()
    {
    RegionId = 1,
Region_name = regionViewModel.Region_name,
RegionActiveYesNo = regionViewModel.RegionActiveYesNo
    };

    if (bl.InsertRegion(region))
    {
    if (region.ErrID != 0)
    {
    DisplayAlert(region.ErrText);
    }
    else
    {
    regionViewModel.RegionId = region.RegionId;
    }
    }
    else
    {
    DisplayAlert(MsgText(region));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { regionViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, RegionViewModel regionViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (regionViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Region region = new Region()
    {
    RegionId = regionViewModel.RegionId,
Region_name = regionViewModel.Region_name,
RegionActiveYesNo = regionViewModel.RegionActiveYesNo
    };

    if (bl.UpdateRegion(region))
    {
    if (region.ErrID != 0)
    {
    DisplayAlert(region.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(region));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { regionViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, RegionViewModel regionViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (regionViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Region region = bl.GetRegionById(regionViewModel.RegionId);

    if (bl.DeleteRegion(region.RegionId, region))
    {
    if (region.ErrID != 0)
    {
    DisplayAlert(region.ErrText);
    }
    }
    else
    {
    DisplayAlert("RegionId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { regionViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Region region)
    {
    string msg = string.Empty;

    if (region != null)
    {

    Dictionary<string, string>
    isVal = bl.RegionIsValid(region);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Region cannot be null.";
    }

    return msg;
    }

    }
  
    }
  