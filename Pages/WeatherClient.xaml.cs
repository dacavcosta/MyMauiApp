using Android.App;

namespace MyMauiApp;

public partial class WeatherClient : BasePage
{
    public WeatherClient()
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