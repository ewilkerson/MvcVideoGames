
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

    
    public partial class AdminPlatformXmlRepository : SerializeDeserializeXmlRepository, IPlatformRepository
    {

    #region AdminPlatformXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlPlatform;

    public AdminPlatformXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlPlatform = xmlFolder + "\\PlatformXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlPlatform))
    {
    File.WriteAllText(xmlPlatform, "<?xml version=\"1.0\" encoding=\"utf-8\"?><PlatformXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><PlatformLists></PlatformLists></PlatformXml>");
    }


    }

    public IEnumerable<Platform> GetPlatforms()
    {
    List<Platform> platformLists = new List<Platform>();

    try
    {
    PlatformXml platformXml = XmlDeserialize<PlatformXml>(xmlPlatform);
    platformLists = platformXml.PlatformLists;
    platformLists.Sort((u1, u2) => u1.PlatformId.CompareTo(u2.PlatformId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return platformLists;
    }

    public Platform GetPlatformById(int platformId)
    {
    Platform platform = new Platform();

    try
    {

    if(platformId != 0)
    {

    List<Platform> platformLists = new List<Platform>();

    PlatformXml platformXml = XmlDeserialize<PlatformXml>(xmlPlatform);
    platformLists = platformXml.PlatformLists.Where(a => a.PlatformId == platformId).ToList();
    platformLists.Sort((u1, u2) => u1.PlatformId.CompareTo(u2.PlatformId));
    platform = platformLists.FirstOrDefault();

    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "platformId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(platform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return platform;
    }

    public Platform InsertPlatform(Platform platform)
    {

    try
    {
    if(platform != null)
    {
    if(platform.PlatformId != 0)
    {

    PlatformXml platformXml = XmlDeserialize<PlatformXml>(xmlPlatform);

    if (platformXml.PlatformLists == null)
    {
    platformXml.PlatformLists = new List<Platform>();
    }

    platformXml.PlatformLists.Sort((u1, u2) => u1.PlatformId.CompareTo(u2.PlatformId));
    platform.PlatformId = platformXml.PlatformLists.Count == 0 ? 1 : platformXml.PlatformLists.Max(x => x.PlatformId) + 1;
    platformXml.PlatformLists.Add(platform);
    XmlSerialize(platformXml, xmlPlatform);

    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "PlatformId cannot be zero.";
    }

    }
    else
    {
    platform = new Platform(){
    ErrID = 1,
    ErrText = "Platform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(platform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return platform;
    }

    public Platform UpdatePlatform(Platform platform)
    {

    try
    {
    if(platform != null)
    {
    if(platform.PlatformId != 0)
    {

    PlatformXml platformXml = XmlDeserialize<PlatformXml>(xmlPlatform);

    if (platformXml.PlatformLists == null)
    {
    platformXml.PlatformLists = new List<Platform>();
    }

    foreach (Platform _platform in platformXml.PlatformLists)
    {
    if (_platform.PlatformId == platform.PlatformId)
    {
    _platform.Platform_name = platform.Platform_name;
_platform.PlatformActiveYesNo = platform.PlatformActiveYesNo;

    _platform.UpdateUserName = platform.UpdateUserName;
    _platform.UpdateFullName = platform.UpdateFullName;
    _platform.UpdateDate = platform.UpdateDate;
    XmlSerialize(platformXml, xmlPlatform);
    break;
    }
    }

    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "PlatformId cannot be zero.";
    }

    }
    else
    {
    platform = new Platform(){
    ErrID = 1,
    ErrText = "Platform cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(platform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return platform;
    }

    public Platform DeletePlatform(int platformId, Platform platform)
    {

    try
    {

    if(platform != null)
    {
    if(platformId != 0)
    {

    PlatformXml platformXml = XmlDeserialize<PlatformXml>(xmlPlatform);

    if (platformXml.PlatformLists == null)
    {
    platformXml.PlatformLists = new List<Platform>();
    }

    platformXml.PlatformLists.RemoveAll(x => x.PlatformId == platformId);
    XmlSerialize(platformXml, xmlPlatform);

    platform.DeleteTrueFalse = true;

    }
    else
    {
    platform.ErrID = 1;
    platform.ErrText = "platformId cannot be zero.";
    }
    }
    else
    {
    platform = new Platform(){
    ErrID = 1,
    ErrText = "Platform cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(platform);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return platform;
    }

    private void XmlErrors(Platform platform)
    {
    platform.ErrID = 1;
    platform.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  