
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Areas.Admin.Controllers
    {
    public abstract class AdminBaseObjectController : Controller
    {
    // GET: Admin/Default
    public AdminBaseObjectController()
    {

    ViewData["editYesNo"] = false;
    ViewData["buttonEditYesNo"] = false;
    ViewData["buttonUnsignedYesNo"] = false;
    ViewData["buttonApprovedYesNo"] = false;

    if (!SessionAdminBool())
    {
    RedirectToAction("Index", "Home", new { area = "" });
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

    protected bool SessionAdminBool()
    {
    bool sessionAdminBool = SessionBool() && ((int)System.Web.HttpContext.Current.Session[SessionName() + "UserInfoAccessLevelID"] == (int)EnumUserInfoAccessLevelID.SuperAccessLevelSr || (int)System.Web.HttpContext.Current.Session[SessionName() + "UserInfoAccessLevelID"] == (int)EnumUserInfoAccessLevelID.SuperAccessLevelJr);
    return sessionAdminBool;
    }

    protected bool SessionApproveBool()
    {
    bool sessionApproveBool = SessionAdminBool() || ((int)System.Web.HttpContext.Current.Session[SessionName() + "UserInfoAccessLevelID"] == (int)EnumUserInfoAccessLevelID.ApproveAccessLevel);
    return sessionApproveBool;
    }

    protected void ButtonEditApprovedYesNo(int id, int statusID)
    {

    int id2 = id;
    bool idYesNo = id != 0 && id2 == id;
    ViewData["editYesNo"] = idYesNo && statusID == (int)EnumUserInfoStatus.Created;
    ViewData["buttonEditYesNo"] = idYesNo && statusID == (int)EnumUserInfoStatus.Created;
    ViewData["buttonUnsignedYesNo"] = idYesNo && statusID == (int)EnumUserInfoStatus.Signed;
    ViewData["buttonApprovedYesNo"] = idYesNo && (statusID == (int)EnumUserInfoStatus.Signed || statusID == (int)EnumUserInfoStatus.Approved || statusID == (int)EnumUserInfoStatus.Rejected ) && SessionApproveBool();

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
  