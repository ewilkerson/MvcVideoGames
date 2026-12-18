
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
    
    public class TelerikMvc2RegionController : AdminBaseObjectController
    {
    // GET: Region
    private IRegionBL bl;

    public TelerikMvc2RegionController()
    {
    bl = new AdminRegionBL(new AdminRegionXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(regionViewModels);
    }

    // GET: Region/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Region region = bl.GetRegionById((int)id);
    if (region == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RegionViewModel regionViewModel = new RegionViewModel()
    {
    RegionId = region.RegionId,
Region_name = region.Region_name,
RegionActiveYesNo = region.RegionActiveYesNo
    };

    return View(regionViewModel);

    }


    // GET: Region/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Region/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(RegionViewModel regionViewModel)
    {
    try
    {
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
    if (region.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Region", new { id = region.RegionId, area = "Admin" });
    }
    else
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
    return View(regionViewModel);
    }

    // GET: Region/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Region region = bl.GetRegionById((int)id);
    if (region == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RegionViewModel regionViewModel = new RegionViewModel()
    {
    RegionId = region.RegionId,
Region_name = region.Region_name,
RegionActiveYesNo = region.RegionActiveYesNo
    };

    return View(regionViewModel);

    }

    // POST: Region/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, RegionViewModel regionViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (region.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Region", new { id = region.RegionId, area = "Admin" });
    }
    else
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
    return View(regionViewModel);
    }


    // POST: Region/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Region region = bl.GetRegionById(id);
    if (region != null)
    {

    if (bl.DeleteRegion(id, region))
    {
    if (region.ErrID != 0)
    {
    msg = region.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "RegionId cannot be zero.";
    }
    }
    else
    {
    msg = "Region is null.";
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
  