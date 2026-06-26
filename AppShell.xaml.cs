using MyMauiApp.Pages;

namespace MyMauiApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(TipCalculatorPage), typeof(TipCalculatorPage));
        Routing.RegisterRoute(nameof(MovieDetailPage), typeof(MovieDetailPage));
        Routing.RegisterRoute(nameof(AstronomicalBodyPage), typeof(AstronomicalBodyPage));
        //MauiIcons.Fluent.FluentIcons.Home20
    }
}
