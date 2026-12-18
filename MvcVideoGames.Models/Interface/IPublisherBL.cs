
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IPublisherBL
    {

    #region IPublisherBL

    IEnumerable<Publisher>GetPublishers();

    Publisher GetPublisherById(int publisherId);

    bool InsertPublisher(Publisher publisher);

    bool UpdatePublisher(Publisher publisher);

    bool DeletePublisher(int publisherId,Publisher publisher);

    Dictionary<string,string> PublisherIsValid(Publisher publisher);

    #endregion
    }
  

    }
  