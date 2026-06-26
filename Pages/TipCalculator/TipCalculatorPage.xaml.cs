using static MyMauiApp.SharedResources;

namespace MyMauiApp.Pages;

public partial class TipCalculatorPage : BasePage
{
    public TipCalculatorPage()
    {
        InitializeComponent();

        ResetBillValues();

        billEntry.TextChanged += (s, e) => CalculateTip(RoundTip.None);
        roundUp.Clicked += (s, e) => CalculateTip(RoundTip.Up);
        roundDown.Clicked += (s, e) => CalculateTip(RoundTip.Down);

        tipPercentageSlider.ValueChanged += (s, e) =>
        {
            double pct = Math.Round(e.NewValue, 0);
            tipPercentage.Text = pct + "%";
            CalculateTip(RoundTip.None);
        };

        NormalTip.Clicked += (s, e) => SetTip(PresetTip.Normal);
        GenerousTip.Clicked += (s, e) => SetTip(PresetTip.Generous);
    }

    void CalculateTip(RoundTip roundTip)
    {
        double t;
        if(Double.TryParse(billEntry.Text, out t) && t > 0)
        {
            double pct = Math.Round(tipPercentageSlider.Value, 0);
            double tip = Math.Round(t * (pct / 100), 2);

            double final = t + tip;

            if (roundTip == RoundTip.Up)
            {
                final = Math.Ceiling(final);
                tip = final - t;
            }
            else if(roundTip == RoundTip.Down)
            {
                final = Math.Floor(final);
                tip = final - t;
            }

            tipOutput.Text = tip.ToString("C");
            totalOutput.Text = final.ToString("C");
        }
    }

    private void SetTip(PresetTip tip)
    {
        tipPercentageSlider.Value =  tip switch
        {
            PresetTip.Normal => 15,
            PresetTip.Generous => 20,
            _ => tipPercentageSlider.Value
        };
    }

    private void ResetBillValues()
    {
        billEntry.Text = tipOutput.Text = totalOutput.Text ="0.00";
        tipPercentageSlider.Value = 15;
        tipPercentage.Text = $"{tipPercentageSlider.Value}%";
    }
}