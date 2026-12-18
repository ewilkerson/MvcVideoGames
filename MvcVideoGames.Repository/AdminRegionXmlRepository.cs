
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

    
    public partial class AdminRegionXmlRepository : SerializeDeserializeXmlRepository, IRegionRepository
    {

    #region AdminRegionXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlRegion;

    public AdminRegionXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlRegion = xmlFolder + "\\RegionXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlRegion))
    {
    File.WriteAllText(xmlRegion, "<?xml version=\"1.0\" encoding=\"utf-8\"?><RegionXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><RegionLists></RegionLists></RegionXml>");
    }


    }

    public IEnumerable<Region> GetRegions()
    {
    List<Region> regionLists = new List<Region>();

    try
    {
    RegionXml regionXml = XmlDeserialize<RegionXml>(xmlRegion);
    regionLists = regionXml.RegionLists;
    regionLists.Sort((u1, u2) => u1.RegionId.CompareTo(u2.RegionId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return regionLists;
    }

    public Region GetRegionById(int regionId)
    {
    Region region = new Region();

    try
    {

    if(regionId != 0)
    {

    List<Region> regionLists = new List<Region>();

    RegionXml regionXml = XmlDeserialize<RegionXml>(xmlRegion);
    regionLists = regionXml.RegionLists.Where(a => a.RegionId == regionId).ToList();
    regionLists.Sort((u1, u2) => u1.RegionId.CompareTo(u2.RegionId));
    region = regionLists.FirstOrDefault();

    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "regionId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(region);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return region;
    }

    public Region InsertRegion(Region region)
    {

    try
    {
    if(region != null)
    {
    if(region.RegionId != 0)
    {

    RegionXml regionXml = XmlDeserialize<RegionXml>(xmlRegion);

    if (regionXml.RegionLists == null)
    {
    regionXml.RegionLists = new List<Region>();
    }

    regionXml.RegionLists.Sort((u1, u2) => u1.RegionId.CompareTo(u2.RegionId));
    region.RegionId = regionXml.RegionLists.Count == 0 ? 1 : regionXml.RegionLists.Max(x => x.RegionId) + 1;
    regionXml.RegionLists.Add(region);
    XmlSerialize(regionXml, xmlRegion);

    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "RegionId cannot be zero.";
    }

    }
    else
    {
    region = new Region(){
    ErrID = 1,
    ErrText = "Region cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(region);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return region;
    }

    public Region UpdateRegion(Region region)
    {

    try
    {
    if(region != null)
    {
    if(region.RegionId != 0)
    {

    RegionXml regionXml = XmlDeserialize<RegionXml>(xmlRegion);

    if (regionXml.RegionLists == null)
    {
    regionXml.RegionLists = new List<Region>();
    }

    foreach (Region _region in regionXml.RegionLists)
    {
    if (_region.RegionId == region.RegionId)
    {
    _region.Region_name = region.Region_name;
_region.RegionActiveYesNo = region.RegionActiveYesNo;

    _region.UpdateUserName = region.UpdateUserName;
    _region.UpdateFullName = region.UpdateFullName;
    _region.UpdateDate = region.UpdateDate;
    XmlSerialize(regionXml, xmlRegion);
    break;
    }
    }

    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "RegionId cannot be zero.";
    }

    }
    else
    {
    region = new Region(){
    ErrID = 1,
    ErrText = "Region cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(region);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return region;
    }

    public Region DeleteRegion(int regionId, Region region)
    {

    try
    {

    if(region != null)
    {
    if(regionId != 0)
    {

    RegionXml regionXml = XmlDeserialize<RegionXml>(xmlRegion);

    if (regionXml.RegionLists == null)
    {
    regionXml.RegionLists = new List<Region>();
    }

    regionXml.RegionLists.RemoveAll(x => x.RegionId == regionId);
    XmlSerialize(regionXml, xmlRegion);

    region.DeleteTrueFalse = true;

    }
    else
    {
    region.ErrID = 1;
    region.ErrText = "regionId cannot be zero.";
    }
    }
    else
    {
    region = new Region(){
    ErrID = 1,
    ErrText = "Region cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(region);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return region;
    }

    private void XmlErrors(Region region)
    {
    region.ErrID = 1;
    region.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  