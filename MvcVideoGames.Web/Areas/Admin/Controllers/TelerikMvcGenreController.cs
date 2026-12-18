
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
    
    public class TelerikMvcGenreController : AdminBaseObjectController
    {
    private IGenreBL bl;

    public TelerikMvcGenreController()
    {
    bl = new AdminGenreBL(new AdminGenreXmlRepository());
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

    List<GenreViewModel> genreViewModels = new List<GenreViewModel>();
    IEnumerable<Genre> genres = bl.GetGenres();
    foreach (var genre in genres)
    {
    genreViewModels.Add(new GenreViewModel()
    {
    GenreId = genre.GenreId,
Genre_name = genre.Genre_name,
GenreActiveYesNo = genre.GenreActiveYesNo
    });
    }
    return Json(genreViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, GenreViewModel genreViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (genreViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Genre genre = new Genre()
    {
    GenreId = 1,
Genre_name = genreViewModel.Genre_name,
GenreActiveYesNo = genreViewModel.GenreActiveYesNo
    };

    if (bl.InsertGenre(genre))
    {
    if (genre.ErrID != 0)
    {
    DisplayAlert(genre.ErrText);
    }
    else
    {
    genreViewModel.GenreId = genre.GenreId;
    }
    }
    else
    {
    DisplayAlert(MsgText(genre));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { genreViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, GenreViewModel genreViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (genreViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Genre genre = new Genre()
    {
    GenreId = genreViewModel.GenreId,
Genre_name = genreViewModel.Genre_name,
GenreActiveYesNo = genreViewModel.GenreActiveYesNo
    };

    if (bl.UpdateGenre(genre))
    {
    if (genre.ErrID != 0)
    {
    DisplayAlert(genre.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(genre));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { genreViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, GenreViewModel genreViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (genreViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Genre genre = bl.GetGenreById(genreViewModel.GenreId);

    if (bl.DeleteGenre(genre.GenreId, genre))
    {
    if (genre.ErrID != 0)
    {
    DisplayAlert(genre.ErrText);
    }
    }
    else
    {
    DisplayAlert("GenreId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { genreViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Genre genre)
    {
    string msg = string.Empty;

    if (genre != null)
    {

    Dictionary<string, string>
    isVal = bl.GenreIsValid(genre);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Genre cannot be null.";
    }

    return msg;
    }

    }
  
    }
  