
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IViewGamePublisherXmlRepository
    {

    GamePublisherApprove InsertViewGamePublisherApprove(int gamePublisherId);
    GamePublisherApprove DeleteViewGamePublisherApprove(int gamePublisherId);
    GamePublisherLog InsertViewGamePublisherLogXml(int gamePublisherId, string noteMessage);

    }
  

    }
  