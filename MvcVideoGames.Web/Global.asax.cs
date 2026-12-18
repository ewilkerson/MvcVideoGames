
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Microsoft.Ajax.Utilities;
using MvcVideoGames.BL;
using MvcVideoGames.Models;
using MvcVideoGames.Models.Interface;
using MvcVideoGames.Repository;
using MvcVideoGames.Web.Controllers;

namespace MvcVideoGames.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            string sessionId = Session.SessionID;
            string sessionName = "MvcVideoGames_";

            if (!(Session.Count != 0 && (int)Session[sessionName + "UserInfoID"] != 0))
            {

                string userInfoUserName = User.Identity.Name;
                //string userInfoUserName = "blakler1";
                /*            LoadUserInfo loadUserInfo = new LoadUserInfo()
                {
                UserInfoID = 3,
                UserInfoUserIdentityName = "earlw",
                UserInfoUserName = userInfoUserName,
                UserInfoFullName = "Earl L. Wilkerson Jr.",
                UserInfoEmailAddress = "earl.wilkerson.jr@gmail.com",
                UserInfoJobTitle = "Software Engineering",
                UserInfoActiveYesNo = true,
                UserInfoAccessLevelName = "Super Access Level",
                UserInfoAccessLevelID = 1
                };
                */

                ILoadUserInfoStringBL bl =
                new LoadUserInfoStringBL(new LoadUserInfoStringSqlXmlRepository());
                LoadUserInfo loadUserInfo = bl.GetLoadUserInfoByString(userInfoUserName);

                Session[sessionName + "UserInfoUserName"] = string.Empty;
                Session[sessionName + "UserInfoUserIdentityName"] = string.Empty;
                Session[sessionName + "UserInfoID"] = 0;
                Session[sessionName + "UserInfoFullName"] = string.Empty;
                Session[sessionName + "UserInfoEmailAddress"] = string.Empty;
                Session[sessionName + "UserInfoJobTitle"] = string.Empty;
                Session[sessionName + "UserInfoAccessLevelID"] = 0;
                Session[sessionName + "UserInfoActiveYesNo"] = false;
                Session[sessionName + "UserInfoAccessLevelName"] = string.Empty;

                if (loadUserInfo != null && loadUserInfo.UserInfoAccessLevelID != 0)
                {
                    Session[sessionName + "UserInfoID"] = loadUserInfo.UserInfoID;
                    Session[sessionName + "UserInfoUserIdentityName"] = loadUserInfo.UserInfoUserIdentityName;
                    Session[sessionName + "UserInfoUserName"] = loadUserInfo.UserInfoUserName;
                    Session[sessionName + "UserInfoFullName"] = loadUserInfo.UserInfoFullName;
                    Session[sessionName + "UserInfoEmailAddress"] = loadUserInfo.UserInfoEmailAddress;
                    Session[sessionName + "UserInfoJobTitle"] = loadUserInfo.UserInfoJobTitle;
                    Session[sessionName + "UserInfoAccessLevelID"] = loadUserInfo.UserInfoAccessLevelID;
                    Session[sessionName + "UserInfoActiveYesNo"] = loadUserInfo.UserInfoActiveYesNo;
                    Session[sessionName + "UserInfoAccessLevelName"] = loadUserInfo.UserInfoAccessLevelName;
                }
                else
                {
                    Log4ExceptionConnDb.Ex(new Exception("User not found. UserName: " + userInfoUserName));
                    ControllerExecute("AccessDenied");
                    Session.Abandon();
                    Response.End();
                }
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = HttpContext.Current.Server.GetLastError();

            if (ex != null)
            {
                Log4ExceptionConnDb.Ex(ex);
                ControllerExecute("Index");
                Response.End();
            }
        }

        protected IController ControllerExecute(string action)
        {
            IController controller = new ErrorController();

            if (!string.IsNullOrWhiteSpace(action))
            {
                HttpContextWrapper contextWrapper = new HttpContextWrapper(this.Context);

                RouteData routeData = new RouteData();
                routeData.Values.Add("controller", "Error");
                routeData.Values.Add("action", action);

                RequestContext requestContext = new RequestContext(contextWrapper, routeData);
                controller.Execute(requestContext);
            }
            else
            {
                Log4ExceptionConnDb.Ex(new Exception("Action cannot be null or white space"));
            }

            return controller;
        }


    }
}

