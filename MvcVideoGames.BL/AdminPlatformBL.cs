
    using System;
    using System.Collections.Generic;
    using MvcVideoGames.Models;
    using MvcVideoGames.Models.Interface;

    namespace MvcVideoGames.BL
    {

    
    public partial class AdminPlatformBL:IPlatformBL
    {

    #region AdminPlatformBL

    private readonly IPlatformRepository _context;

    public AdminPlatformBL(IPlatformRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Platform>
    GetPlatforms()
    {
    return this._context.GetPlatforms();
    }

    public Platform GetPlatformById(int platformId)
    {
    return this._context.GetPlatformById(platformId);
    }

    public bool InsertPlatform(Platform platform)
    {

    Dictionary<string, string> isVal = PlatformIsValid(platform);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertPlatform(platform);
    }
    return val;
    }

    public bool UpdatePlatform(Platform platform)
    {
    Dictionary<string, string> isVal = PlatformIsValid(platform);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdatePlatform(platform);
    }
    return val;
    }

    public bool DeletePlatform(int platformId, Platform platform)
    {

    bool val = platformId != 0;

    if(val)
    {
    this._context.DeletePlatform(platformId, platform);
    }
    return val;
    }

    public Dictionary<string,string>PlatformIsValid(Platform platform)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (platform != null){
    
    if (platform.PlatformId == 0)
    {
    isVal.Add("PlatformId", "Platform Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(platform.Platform_name))
    {
    isVal.Add("Platform_name", "Platform name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("platform", "platform cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  