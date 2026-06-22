namespace MyMauiApp.Views;

public partial class MovieDetailPage : BasePage
{
	public MovieDetailPage()
	{
        BindingContext = App.MainViewModel.SelectedMovie;
		InitializeComponent();
	}
}