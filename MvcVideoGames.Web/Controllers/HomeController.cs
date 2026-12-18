
using MvcVideoGames.BL;
using MvcVideoGames.Models;
using MvcVideoGames.Models.Interface;
using MvcVideoGames.Repository;
using MvcVideoGames.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace MvcVideoGames.Web.Controllers
{
    public class HomeController : BaseController
    {
        private IViewGamePublisherBL bl;

        public HomeController()
        {
            bl = new ViewGamePublisherBL(new ViewGamePublisherXmlRepository());
        }

        public ActionResult Index()
        {
            List<ViewGamePublisherViewModel> viewGamePublisherViewModels = new List<ViewGamePublisherViewModel>();
            int userInfoID = SessionBool() ? (int)Session[SessionName() + "UserInfoID"] : 0;
            IEnumerable<ViewGamePublisher> viewGamePublishers = bl.GetViewGamePublishers(userInfoID);
            foreach (var viewGamePublisher in viewGamePublishers)
            {
                viewGamePublisherViewModels.Add(new ViewGamePublisherViewModel()
                {
                    GamePublisherId = viewGamePublisher.GamePublisherId,
                    GamePublisherUserInfoStatusID = viewGamePublisher.GamePublisherUserInfoStatusID,
                    GamePublisherUserInfoCompanyID = viewGamePublisher.GamePublisherUserInfoCompanyID,
                    GameId = viewGamePublisher.GameId,
                    PublisherId = viewGamePublisher.PublisherId,
                    GamePublisherActiveYesNo = viewGamePublisher.GamePublisherActiveYesNo,
                    UserInfoCompanyName = viewGamePublisher.UserInfoCompanyName,
                    UserInfoStatusName = viewGamePublisher.UserInfoStatusName,
                    Game_name = viewGamePublisher.Game_name,
                    Publisher_name = viewGamePublisher.Publisher_name

                });
            }

            return View(viewGamePublisherViewModels);
        }



    }

}
