namespace MyMauiApp.Views;

public partial class MoviesListPage : BasePage
{
	public MoviesListPage()
	{
		InitializeComponent();
	}

    private async void ListView_ItemTapped(object sender, ItemTappedEventArgs e)
    {
		ViewModels.MovieViewModel movie = (ViewModels.MovieViewModel)e.Item;
		//await Navigation.PushAsync(new Views.MovieDetailPage(movie));
        var navigationParameter = new ShellNavigationQueryParameters
        {
            {"Movie", movie}
        };
        await Shell.Current.GoToAsync("MovieDetailPage", navigationParameter);
    }

    private void MenuItem_Clicked(object sender, EventArgs e)
    {
        MenuItem menuItem = (MenuItem)sender;
        ViewModels.MovieViewModel movie = (ViewModels.MovieViewModel)menuItem.BindingContext;
        App.MainViewModel?.DeleteMovie(movie);
    }
}