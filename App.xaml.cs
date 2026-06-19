namespace MyMauiApp;

public partial class App : Application
{
	public static ViewModels.MovieListViewModel? MainViewModel { get; private set; }
	public App()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(MyMauiApp.MainPage), typeof(MyMauiApp.MainPage));
	}

	protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell());
#if WINDOWS
        window.Width = 500;
        window.Height = 300;
#endif
		MainViewModel = new();
		MainViewModel.RefreshMovies().ContinueWith((s) => { });
		
		return window;
    }
}
