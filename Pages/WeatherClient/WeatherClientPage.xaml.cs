using Android.App;

namespace MyMauiApp.Pages;

public partial class WeatherClientPage : BasePage
{
    public WeatherClientPage()
    {
        InitializeComponent();
        BindingContext = new Models.WeatherData ();
    }

     private async void btnRefresh_Clicked(object sender, EventArgs e)
    {
        btnRefresh.IsEnabled = false;
        actIsBusy.IsRunning = true;

        BindingContext =  await Services.WeatherServer.GetWeather(txtPostalCode.Text);

        btnRefresh.IsEnabled = true;
        actIsBusy.IsRunning = false;
    }
}