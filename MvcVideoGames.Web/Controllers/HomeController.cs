
    using MvcVideoGames.Models;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Web.Mvc;
    using System.Web.UI.WebControls;
    using MvcVideoGames.Repository;
    using MvcVideoGames.Web.Models;

    namespace MvcVideoGames.Web.Controllers
    {
    public class HomeController : BaseController
    {
    private void temperatureUnit()
    {
    IList<ListItem> temperatureUnitsList = new List<ListItem>();
    foreach (int tu in Enum.GetValues(typeof(EnumTemperatureUnit)))
    {
    if (tu != 0)
    {
    ListItem item = new ListItem(Enum.GetName(typeof(EnumTemperatureUnit), tu), tu.ToString());
    temperatureUnitsList.Add(item);
    }
    }

    ViewData["TemperatureUnits"] = temperatureUnitsList;

    }

    public ActionResult Index()
    {
    temperatureUnit();
    return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Index(ConvertTemperatureViewModel convertTemperatureViewModel)
    {
    try
    {
    if (convertTemperatureViewModel != null && ModelState.IsValid)
    {

    ConvertTemperature convertTemperature = new ConvertTemperature(){
    Temperature = convertTemperatureViewModel.Temperature,
    TemperatureUnitEnum = convertTemperatureViewModel.TemperatureUnitEnum
    };

    if (convertTemperature.TemperatureUnitEnum == EnumTemperatureUnit.Celsius)
    {
    convertTemperature.FahrenheitKelvinTemperature();
    }
    else if (convertTemperature.TemperatureUnitEnum == EnumTemperatureUnit.Fahrenheit)
    {
    convertTemperature.CelsiusKelvinTemperature();
    }
    else if (convertTemperature.TemperatureUnitEnum == EnumTemperatureUnit.Kelvin)
    {
    convertTemperature.CelsiusFahrenheitTemperature();
    }

    if (convertTemperature.ErrID != 0)
    {
    DisplayAlert(convertTemperature.ErrText);
    } else {
    convertTemperatureViewModel.Results = convertTemperature.Results;
    }

    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    temperatureUnit();

    return View(convertTemperatureViewModel);
    }

    public ActionResult ContactUs()
    {
    return View();
    }

    // POST: Contact Us
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult ContactUs(ContactUsViewModel contactUsViewModel)
    {
    try
    {
    if (contactUsViewModel != null && ModelState.IsValid)
    {
    ContactUs contactUs = new ContactUs()
    {
    FullName = contactUsViewModel.FullName,
    EmailAddress = contactUsViewModel.EmailAddress,
    Comments = contactUsViewModel.Comments
    };

    ContactUsMailMessageObject contactUsMailMessageObject = new ContactUsMailMessageObject();
    contactUsMailMessageObject.ContactUsMailMessage(contactUs);
    Response.Redirect("~", false);

    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(contactUsViewModel);
    }


    }

    }
  