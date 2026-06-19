using MyMauiApp.ViewModels;

namespace MyMauiApp.Views;

public partial class MovieDetailPage : BasePage, IQueryAttributable
{
	public MovieDetailPage()
	{
		InitializeComponent();
	}

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Movie", out var movieObj) && movieObj is MovieViewModel movie)
            BindingContext = movie;
    }
}