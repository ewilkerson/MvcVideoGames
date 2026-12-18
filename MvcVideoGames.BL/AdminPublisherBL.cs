
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminPublisherBL:IPublisherBL
    {

    #region AdminPublisherBL

    private readonly IPublisherRepository _context;

    public AdminPublisherBL(IPublisherRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Publisher>
    GetPublishers()
    {
    return this._context.GetPublishers();
    }

    public Publisher GetPublisherById(int publisherId)
    {
    return this._context.GetPublisherById(publisherId);
    }

    public bool InsertPublisher(Publisher publisher)
    {

    Dictionary<string, string> isVal = PublisherIsValid(publisher);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertPublisher(publisher);
    }
    return val;
    }

    public bool UpdatePublisher(Publisher publisher)
    {
    Dictionary<string, string> isVal = PublisherIsValid(publisher);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdatePublisher(publisher);
    }
    return val;
    }

    public bool DeletePublisher(int publisherId, Publisher publisher)
    {

    bool val = publisherId != 0;

    if(val)
    {
    this._context.DeletePublisher(publisherId, publisher);
    }
    return val;
    }

    public Dictionary<string,string>PublisherIsValid(Publisher publisher)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (publisher != null){
    
    if (publisher.PublisherId == 0)
    {
    isVal.Add("PublisherId", "Publisher Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(publisher.Publisher_name))
    {
    isVal.Add("Publisher_name", "Publisher name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("publisher", "publisher cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  