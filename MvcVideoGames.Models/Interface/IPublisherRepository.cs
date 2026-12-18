
    using System;
    using System.Collections.Generic;

    namespace MvcVideoGames.Models.Interface
    {

    
    public interface IPublisherRepository
    {

    #region IPublisherRepository

    IEnumerable<Publisher>GetPublishers();

    Publisher GetPublisherById(int publisherId);

    Publisher InsertPublisher(Publisher publisher);

    Publisher UpdatePublisher(Publisher publisher);

    Publisher DeletePublisher(int publisherId,Publisher publisher);

    #endregion
    }
  

    }
  