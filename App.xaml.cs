using MyMauiApp.Repositories;

namespace MyMauiApp;

public partial class App : Application
{
	public static PersonRepository PersonRepo {get; private set; }
	public static ViewModels.MovieListViewModel? MainViewModel { get; private set; }

	public App(PersonRepository repo)
	{
		InitializeComponent();
		PersonRepo = repo;
		
		Routing.RegisterRoute(nameof(Pages.MainPage), typeof(Pages.MainPage));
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
