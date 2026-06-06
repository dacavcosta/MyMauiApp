namespace MyMauiApp;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnCounterClicked(object sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}

	private void OnNavigateClicked(object sender, EventArgs e)
	{
		switch (sender)
		{
			case Button btn when btn == ToPhoneWordTranslatorBtn:
				Shell.Current.GoToAsync("PhoneWordTranslator");
				break;
			case Button btn when btn == ToNotesBtn:
				Shell.Current.GoToAsync("Notes");
				break;
			case Button btn when btn == ToAlignmentBtn:
				Shell.Current.GoToAsync("Alignment");
				break;
			default:
				break;
		}
		// Shell.Current.GoToAsync("PhoneWordTranslator");
	}
}

