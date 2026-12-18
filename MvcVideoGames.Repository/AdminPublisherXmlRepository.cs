
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Dapper;
    using System.IO;
    using System.Web;
    using System.Xml.Serialization;
    using System.Linq;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.Repository
    {

    
    public partial class AdminPublisherXmlRepository : SerializeDeserializeXmlRepository, IPublisherRepository
    {

    #region AdminPublisherXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlPublisher;

    public AdminPublisherXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlPublisher = xmlFolder + "\\PublisherXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlPublisher))
    {
    File.WriteAllText(xmlPublisher, "<?xml version=\"1.0\" encoding=\"utf-8\"?><PublisherXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><PublisherLists></PublisherLists></PublisherXml>");
    }


    }

    public IEnumerable<Publisher> GetPublishers()
    {
    List<Publisher> publisherLists = new List<Publisher>();

    try
    {
    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);
    publisherLists = publisherXml.PublisherLists;
    publisherLists.Sort((u1, u2) => u1.PublisherId.CompareTo(u2.PublisherId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return publisherLists;
    }

    public Publisher GetPublisherById(int publisherId)
    {
    Publisher publisher = new Publisher();

    try
    {

    if(publisherId != 0)
    {

    List<Publisher> publisherLists = new List<Publisher>();

    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);
    publisherLists = publisherXml.PublisherLists.Where(a => a.PublisherId == publisherId).ToList();
    publisherLists.Sort((u1, u2) => u1.PublisherId.CompareTo(u2.PublisherId));
    publisher = publisherLists.FirstOrDefault();

    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "publisherId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(publisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return publisher;
    }

    public Publisher InsertPublisher(Publisher publisher)
    {

    try
    {
    if(publisher != null)
    {
    if(publisher.PublisherId != 0)
    {

    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);

    if (publisherXml.PublisherLists == null)
    {
    publisherXml.PublisherLists = new List<Publisher>();
    }

    publisherXml.PublisherLists.Sort((u1, u2) => u1.PublisherId.CompareTo(u2.PublisherId));
    publisher.PublisherId = publisherXml.PublisherLists.Count == 0 ? 1 : publisherXml.PublisherLists.Max(x => x.PublisherId) + 1;
    publisherXml.PublisherLists.Add(publisher);
    XmlSerialize(publisherXml, xmlPublisher);

    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "PublisherId cannot be zero.";
    }

    }
    else
    {
    publisher = new Publisher(){
    ErrID = 1,
    ErrText = "Publisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(publisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return publisher;
    }

    public Publisher UpdatePublisher(Publisher publisher)
    {

    try
    {
    if(publisher != null)
    {
    if(publisher.PublisherId != 0)
    {

    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);

    if (publisherXml.PublisherLists == null)
    {
    publisherXml.PublisherLists = new List<Publisher>();
    }

    foreach (Publisher _publisher in publisherXml.PublisherLists)
    {
    if (_publisher.PublisherId == publisher.PublisherId)
    {
    _publisher.Publisher_name = publisher.Publisher_name;
_publisher.PublisherActiveYesNo = publisher.PublisherActiveYesNo;

    _publisher.UpdateUserName = publisher.UpdateUserName;
    _publisher.UpdateFullName = publisher.UpdateFullName;
    _publisher.UpdateDate = publisher.UpdateDate;
    XmlSerialize(publisherXml, xmlPublisher);
    break;
    }
    }

    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "PublisherId cannot be zero.";
    }

    }
    else
    {
    publisher = new Publisher(){
    ErrID = 1,
    ErrText = "Publisher cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(publisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return publisher;
    }

    public Publisher DeletePublisher(int publisherId, Publisher publisher)
    {

    try
    {

    if(publisher != null)
    {
    if(publisherId != 0)
    {

    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);

    if (publisherXml.PublisherLists == null)
    {
    publisherXml.PublisherLists = new List<Publisher>();
    }

    publisherXml.PublisherLists.RemoveAll(x => x.PublisherId == publisherId);
    XmlSerialize(publisherXml, xmlPublisher);

    publisher.DeleteTrueFalse = true;

    }
    else
    {
    publisher.ErrID = 1;
    publisher.ErrText = "publisherId cannot be zero.";
    }
    }
    else
    {
    publisher = new Publisher(){
    ErrID = 1,
    ErrText = "Publisher cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(publisher);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return publisher;
    }

    private void XmlErrors(Publisher publisher)
    {
    publisher.ErrID = 1;
    publisher.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  