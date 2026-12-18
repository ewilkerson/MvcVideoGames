
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web;
    using System.ComponentModel;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Models
    {
    public class ConvertTemperatureViewModel
    {
    private double temperature;

    [Required(ErrorMessage = "This Temperature is required.")]
    [DisplayName("Temperature")]
    [Range(-459.67, 932.00, ErrorMessage = "The temperature must be from -459.67 to 932.00 degrees Celsius, degree Fahrenheit or degrees Kelvin!")]
    [DisplayFormat(DataFormatString = "{0:f}")]
    public double Temperature
    {
    get { return temperature; }
    set { temperature = value; }
    }

    private EnumTemperatureUnit temperatureUnitEnum;

    [DisplayName("Temperature Unit Enum")]
    public EnumTemperatureUnit TemperatureUnitEnum
    {
    get { return temperatureUnitEnum; }
    set { temperatureUnitEnum = value; }
    }

    private string results;

    [DisplayName("Results")]
    [DataType(DataType.Text)]
    [StringLength(50, MinimumLength = 0)]
    public string Results
    {
    get { return results; }
    set { results = value; }
    }

    public ConvertTemperatureViewModel()
    {
    results = string.Empty;
    }


    }

    }
  