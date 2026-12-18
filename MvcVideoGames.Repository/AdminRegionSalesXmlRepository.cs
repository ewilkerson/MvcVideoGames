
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

    
    public partial class AdminRegionSalesXmlRepository : SerializeDeserializeXmlRepository, IRegionSalesRepository
    {

    #region AdminRegionSalesXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlRegionSales;

    public AdminRegionSalesXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlRegionSales = xmlFolder + "\\RegionSalesXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlRegionSales))
    {
    File.WriteAllText(xmlRegionSales, "<?xml version=\"1.0\" encoding=\"utf-8\"?><RegionSalesXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><RegionSalesLists></RegionSalesLists></RegionSalesXml>");
    }


    }

    public IEnumerable<RegionSales> GetRegionSaless()
    {
    List<RegionSales> regionSalesLists = new List<RegionSales>();

    try
    {
    RegionSalesXml regionSalesXml = XmlDeserialize<RegionSalesXml>(xmlRegionSales);
    regionSalesLists = regionSalesXml.RegionSalesLists;
    regionSalesLists.Sort((u1, u2) => u1.RegionSalesId.CompareTo(u2.RegionSalesId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return regionSalesLists;
    }

    public RegionSales GetRegionSalesById(int regionSalesId)
    {
    RegionSales regionSales = new RegionSales();

    try
    {

    if(regionSalesId != 0)
    {

    List<RegionSales> regionSalesLists = new List<RegionSales>();

    RegionSalesXml regionSalesXml = XmlDeserialize<RegionSalesXml>(xmlRegionSales);
    regionSalesLists = regionSalesXml.RegionSalesLists.Where(a => a.RegionSalesId == regionSalesId).ToList();
    regionSalesLists.Sort((u1, u2) => u1.RegionSalesId.CompareTo(u2.RegionSalesId));
    regionSales = regionSalesLists.FirstOrDefault();

    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "regionSalesId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(regionSales);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return regionSales;
    }

    public RegionSales InsertRegionSales(RegionSales regionSales)
    {

    try
    {
    if(regionSales != null)
    {
    if(regionSales.RegionSalesId != 0)
    {

    RegionSalesXml regionSalesXml = XmlDeserialize<RegionSalesXml>(xmlRegionSales);

    if (regionSalesXml.RegionSalesLists == null)
    {
    regionSalesXml.RegionSalesLists = new List<RegionSales>();
    }

    regionSalesXml.RegionSalesLists.Sort((u1, u2) => u1.RegionSalesId.CompareTo(u2.RegionSalesId));
    regionSales.RegionSalesId = regionSalesXml.RegionSalesLists.Count == 0 ? 1 : regionSalesXml.RegionSalesLists.Max(x => x.RegionSalesId) + 1;
    regionSalesXml.RegionSalesLists.Add(regionSales);
    XmlSerialize(regionSalesXml, xmlRegionSales);

    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "RegionSalesId cannot be zero.";
    }

    }
    else
    {
    regionSales = new RegionSales(){
    ErrID = 1,
    ErrText = "RegionSales cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(regionSales);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return regionSales;
    }

    public RegionSales UpdateRegionSales(RegionSales regionSales)
    {

    try
    {
    if(regionSales != null)
    {
    if(regionSales.RegionSalesId != 0)
    {

    RegionSalesXml regionSalesXml = XmlDeserialize<RegionSalesXml>(xmlRegionSales);

    if (regionSalesXml.RegionSalesLists == null)
    {
    regionSalesXml.RegionSalesLists = new List<RegionSales>();
    }

    foreach (RegionSales _regionSales in regionSalesXml.RegionSalesLists)
    {
    if (_regionSales.RegionSalesId == regionSales.RegionSalesId)
    {
    _regionSales.Region_id = regionSales.Region_id;
_regionSales.Game_platform_id = regionSales.Game_platform_id;
_regionSales.Num_sales = regionSales.Num_sales;
_regionSales.RegionSalesActiveYesNo = regionSales.RegionSalesActiveYesNo;

    _regionSales.UpdateUserName = regionSales.UpdateUserName;
    _regionSales.UpdateFullName = regionSales.UpdateFullName;
    _regionSales.UpdateDate = regionSales.UpdateDate;
    XmlSerialize(regionSalesXml, xmlRegionSales);
    break;
    }
    }

    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "RegionSalesId cannot be zero.";
    }

    }
    else
    {
    regionSales = new RegionSales(){
    ErrID = 1,
    ErrText = "RegionSales cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(regionSales);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return regionSales;
    }

    public RegionSales DeleteRegionSales(int regionSalesId, RegionSales regionSales)
    {

    try
    {

    if(regionSales != null)
    {
    if(regionSalesId != 0)
    {

    RegionSalesXml regionSalesXml = XmlDeserialize<RegionSalesXml>(xmlRegionSales);

    if (regionSalesXml.RegionSalesLists == null)
    {
    regionSalesXml.RegionSalesLists = new List<RegionSales>();
    }

    regionSalesXml.RegionSalesLists.RemoveAll(x => x.RegionSalesId == regionSalesId);
    XmlSerialize(regionSalesXml, xmlRegionSales);

    regionSales.DeleteTrueFalse = true;

    }
    else
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "regionSalesId cannot be zero.";
    }
    }
    else
    {
    regionSales = new RegionSales(){
    ErrID = 1,
    ErrText = "RegionSales cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(regionSales);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return regionSales;
    }

    private void XmlErrors(RegionSales regionSales)
    {
    regionSales.ErrID = 1;
    regionSales.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  