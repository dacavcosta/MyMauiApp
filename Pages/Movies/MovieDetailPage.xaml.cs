namespace MyMauiApp.Pages;

public partial class MovieDetailPage : BasePage
{
	public MovieDetailPage()
	{
        BindingContext = App.MainViewModel.SelectedMovie;
		InitializeComponent();
	}
}