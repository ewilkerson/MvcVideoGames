
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;

    namespace MvcVideoGames.Web.Controllers
    {
    public class ErrorController : Controller
    {
    // GET: Error

    public ActionResult Index()
    {
    Response.StatusCode = (int)HttpStatusCode.InternalServerError;
    return View("Error");
    }

    public ActionResult BadRequest()
    {
    Response.StatusCode = (int)HttpStatusCode.BadRequest;
    return View();
    }

    public ActionResult AccessDenied()
    {
    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
    return View();
    }


    public ActionResult Forbidden()
    {
    Response.StatusCode = (int)HttpStatusCode.Forbidden;
    return View();
    }

    public ActionResult NotFound()
    {
    Response.StatusCode = (int)HttpStatusCode.NotFound;
    return View();
    }

    }
    }
  