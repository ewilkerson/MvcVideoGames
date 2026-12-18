
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;

    namespace MvcVideoGames.Web.Controllers
    {
    public abstract  class BaseController : Controller
    {
    // GET: Base
    public BaseController()
    {
    if (!SessionBool())
    {
    RedirectToAction("AccessDenied", "Error", new { area = "" });
    }

    }

    protected string SessionName()
    {
    string sessionName = "MvcVideoGames_";
    return sessionName;
    }

    protected bool SessionBool()
    {
    bool sessionBool = System.Web.HttpContext.Current.Session != null && (int)System.Web.HttpContext.Current.Session[SessionName() + "UserInfoAccessLevelID"] != 0 && (bool)System.Web.HttpContext.Current.Session[SessionName() + "UserInfoActiveYesNo"];
    return sessionBool;
    }

    protected string MsgHtml(string msg)
    {
    string msgHtml = string.Empty;

    if (!string.IsNullOrWhiteSpace(msg))
    {

    //<p></p>
    //& - &amp;
    //\n - <br/>
    //\t - &nbsp;
    //\" - &quot;
    //' - &apos;

    msgHtml = msg.Replace("&", "&amp;");
    msgHtml = msgHtml.Replace("\n", "<br>");
    msgHtml = msgHtml.Replace("\t", "&nbsp;");
    msgHtml = msgHtml.Replace("\"", "&quot;");
    msgHtml = msgHtml.Replace("'", "&apos;");

    }

    return msgHtml;
    }


    protected void DisplayAlert(string msg)
    {
    if (!string.IsNullOrWhiteSpace(msg))
    {
    TempData["Msg"] = MsgHtml(msg);
    ModelState.AddModelError("", msg);
    }
    }


    }
    }
  