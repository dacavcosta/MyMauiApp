namespace MyMauiApp.Views;

public partial class StdTipCalculatorPage : BasePage
{
	public StdTipCalculatorPage()
	{
		InitializeComponent();
		billInput.TextChanged += (s, e) => CalculateTip();
	}

	void CalculateTip()
    {
        double bill;

        if (Double.TryParse(billInput.Text, out bill) && bill > 0)
        {
            double tip = Math.Round(bill * 0.15, 2);
            double final = bill + tip;

            tipOutput.Text = tip.ToString("C");
            totalOutput.Text = final.ToString("C");
        }
    }

    void OnLight(object sender, EventArgs e)
    {
        Resources["bgColor"] = Colors.Silver;
        Resources["fgColor"] = Colors.Navy;
    }

    void OnDark(object sender, EventArgs e)
    {
        Resources["bgColor"] = Colors.Navy;
        Resources["fgColor"] = Colors.Silver;
    }

    async void GotoCustom(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(TipCalculatorPage));
    }
}
