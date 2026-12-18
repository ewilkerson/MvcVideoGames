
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
    
    public class TelerikMvc2GenreController : AdminBaseObjectController
    {
    // GET: Genre
    private IGenreBL bl;

    public TelerikMvc2GenreController()
    {
    bl = new AdminGenreBL(new AdminGenreXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(genreViewModels);
    }

    // GET: Genre/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Genre genre = bl.GetGenreById((int)id);
    if (genre == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GenreViewModel genreViewModel = new GenreViewModel()
    {
    GenreId = genre.GenreId,
Genre_name = genre.Genre_name,
GenreActiveYesNo = genre.GenreActiveYesNo
    };

    return View(genreViewModel);

    }


    // GET: Genre/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Genre/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GenreViewModel genreViewModel)
    {
    try
    {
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
    if (genre.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Genre", new { id = genre.GenreId, area = "Admin" });
    }
    else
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
    return View(genreViewModel);
    }

    // GET: Genre/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Genre genre = bl.GetGenreById((int)id);
    if (genre == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GenreViewModel genreViewModel = new GenreViewModel()
    {
    GenreId = genre.GenreId,
Genre_name = genre.Genre_name,
GenreActiveYesNo = genre.GenreActiveYesNo
    };

    return View(genreViewModel);

    }

    // POST: Genre/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, GenreViewModel genreViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (genre.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Genre", new { id = genre.GenreId, area = "Admin" });
    }
    else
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
    return View(genreViewModel);
    }


    // POST: Genre/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Genre genre = bl.GetGenreById(id);
    if (genre != null)
    {

    if (bl.DeleteGenre(id, genre))
    {
    if (genre.ErrID != 0)
    {
    msg = genre.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "GenreId cannot be zero.";
    }
    }
    else
    {
    msg = "Genre is null.";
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
  