namespace MyMauiApp;

using MauiIcons.Core;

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

	private async void OnNavigateClicked(object sender, EventArgs e)
	{
		switch (sender)
		{
			case Button btn when btn == ToPhoneWordTranslatorBtn:
				await Shell.Current.GoToAsync("PhoneWordTranslator");
				break;
			case Button btn when btn == ToNotesBtn:
				await Shell.Current.GoToAsync("Notes");
				break;
			case Button btn when btn == ToAlignmentBtn:
				await Shell.Current.GoToAsync("Alignment");
				break;
			case Button btn when btn == ToTipCalculatorBtn:
				await Shell.Current.GoToAsync("TipCalculator");
				break;
			case Button btn when btn == ToWeatherClientBtn:
				await Shell.Current.GoToAsync("WeatherClient");
				break;
			default:
				break;
		}
	}
}
