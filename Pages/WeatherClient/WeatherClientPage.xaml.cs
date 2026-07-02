using MyMauiApp.Models;

namespace MyMauiApp.Pages;

public partial class WeatherClientPage : BasePage
{
    public WeatherClientPage()
    {
        InitializeComponent();
<<<<<<< HEAD

=======
        
>>>>>>> main
        if(Application.Current.Resources.TryGetValue("IconQuestion", out object resource))
        {
            imgCondition.Source = (FontImageSource)resource;
        }

<<<<<<< HEAD
        BindingContext = new WeatherData ();
=======
        BindingContext = new Models.WeatherData ();
>>>>>>> main
    }

    private async void btnRefresh_Clicked(object sender, EventArgs e)
    {
        btnRefresh.IsEnabled = false;
        actIsBusy.IsRunning = true;

        var weather = await Services.WeatherServer.GetWeather(txtPostalCode.Text);
        
        var conditionIcon = weather.Condition switch
        {
            WeatherType.Sunny => "IconSunny",
            WeatherType.Cloudy => "IconCloudy",
            _ => "IconQuestion",
        };

        if(Application.Current.Resources.TryGetValue(conditionIcon, out object resource))
        {
            imgCondition.Source = (FontImageSource)resource;
        }

        BindingContext =  weather;

        btnRefresh.IsEnabled = true;
        actIsBusy.IsRunning = false;
    }
}