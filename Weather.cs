using System.ComponentModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace Plugins;

public class WeatherPlugin
{
  [Description("Get the weather for a given location.")]
  public static string GetWeather(
    [Description("The location to get the weather for."), Required] string location
    )
  {
    Console.WriteLine($"[GetWeather called for location: {location}]");
    return $"The weather in {location} is clear blue skies with a high of 10°C.";
  }
}