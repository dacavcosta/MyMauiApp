namespace MyMauiApp.Views;

public partial class MoviesListPage : BasePage
{
	public MoviesListPage()
	{
		InitializeComponent();
	}

    private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
		if(e.CurrentSelection.Count == 0)
            return;

        await Shell.Current.GoToAsync(nameof(MovieDetailPage));

        ((CollectionView)sender).SelectedItem = null;
    }

    private void DeleteMovie_Clicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        ViewModels.MovieViewModel movie = (ViewModels.MovieViewModel)button.BindingContext;
        //App.MainViewModel?.DeleteMovie(movie);
    }

    private void SwipeMovie_Clicked(object sender, EventArgs e)
    {
        SwipeItem swipeItem = (SwipeItem)sender;
        ViewModels.MovieViewModel movie = (ViewModels.MovieViewModel)swipeItem.BindingContext;
        //App.MainViewModel?.DeleteMovie(movie);
    }
}