using MyMauiApp.Pages;

namespace MyMauiApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(PhoneWordTranslatorPage), typeof(PhoneWordTranslatorPage));
        Routing.RegisterRoute(nameof(NotesPage), typeof(NotesPage));
        Routing.RegisterRoute(nameof(AlignmentPage), typeof(AlignmentPage));
        Routing.RegisterRoute(nameof(TipCalculatorPage), typeof(TipCalculatorPage));
        Routing.RegisterRoute(nameof(StdTipCalculatorPage), typeof(StdTipCalculatorPage));        
        Routing.RegisterRoute(nameof(WeatherClientPage), typeof(WeatherClientPage));
        Routing.RegisterRoute(nameof(MoviesListPage), typeof(MoviesListPage));
        Routing.RegisterRoute(nameof(MovieDetailPage), typeof(MovieDetailPage));
        Routing.RegisterRoute(nameof(AstronomicalBodyPage), typeof(AstronomicalBodyPage));
        //MauiIcons.Fluent.FluentIcons.Home20
    }
}
