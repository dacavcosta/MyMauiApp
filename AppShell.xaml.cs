namespace MyMauiApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("PhoneWordTranslator", typeof(PhoneWordTranslator));
        Routing.RegisterRoute("Notes", typeof(Notes));
        Routing.RegisterRoute("Alignment", typeof(Alignment));
        Routing.RegisterRoute("TipCalculator", typeof(TipCalculator));
        Routing.RegisterRoute("WeatherClient", typeof(WeatherClient));
    }
}
