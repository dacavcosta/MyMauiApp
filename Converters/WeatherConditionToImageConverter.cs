using System.Globalization;
using MauiIcons.Fluent;
using MyMauiApp.Models;

namespace MyMauiApp.Converters;

internal class WeatherConditionsToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo cultureInfo)
    {
        WeatherType weatherCondition = (WeatherType)(value?? 0);

        return weatherCondition switch
        {
            WeatherType.Sunny => FluentIcons.WeatherSunny20,
            WeatherType.Cloudy => FluentIcons.WeatherCloudy20,
            _ => FluentIcons.Question20,
        };        
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo cultureInfo) =>
        throw new NotImplementedException();
}