using MyMauiApp.Views;

namespace MyMauiApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(PhoneWordTranslator), typeof(PhoneWordTranslator));
        Routing.RegisterRoute(nameof(Notes), typeof(Notes));
        Routing.RegisterRoute(nameof(Alignment), typeof(Alignment));
        Routing.RegisterRoute(nameof(TipCalculator), typeof(TipCalculator));
        Routing.RegisterRoute(nameof(WeatherClient), typeof(WeatherClient));
        Routing.RegisterRoute(nameof(MoviesListPage), typeof(MoviesListPage));
        Routing.RegisterRoute(nameof(MovieDetailPage), typeof(MovieDetailPage));
    }
}
