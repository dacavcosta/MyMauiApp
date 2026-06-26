#nullable enable

namespace MyMauiApp.Pages;

public partial class PhoneWordTranslatorPage : BasePage
{
    //

    public PhoneWordTranslatorPage()
    {
        InitializeComponent();
    }

#nullable enable
    string? translatedNumber;

    private void OnTranslate(object sender, EventArgs e)
    {
        string enteredText = PhonewordText.Text ?? string.Empty;
        translatedNumber = PhonewordTranslator.ToNumber(enteredText);

        if(!string.IsNullOrEmpty(translatedNumber))
        {
            CallButton.IsEnabled = true;
            CallButton.Text = $"Call {translatedNumber}";
        }
        else
        {
            CallButton.IsEnabled = false;
            CallButton.Text = "Call";
        }
    }

    private async void OnCall(object sender, EventArgs e)
    {
        if (await this.DisplayAlertAsync(
            "Dial a Number",
            "Would you like to call " + translatedNumber + "?",
            "Yes",
            "No"))
        {
            try
            {
                if(PhoneDialer.Default.IsSupported && !string.IsNullOrWhiteSpace(translatedNumber))
                {
                    PhoneDialer.Default.Open(translatedNumber);
                }
            }
            catch (ArgumentException)
            {
                await DisplayAlertAsync("Unable to dial", "Phone number was not valid.", "OK");
            }
            catch (Exception)
            {
                await this.DisplayAlertAsync("Unable to dial", "Phone dialing is not supported.", "OK");
            }
        }
    }

    // private void OnSwiped(object sender, SwipedEventArgs e)
    // {
    //     Shell.Current.GoToAsync("..");
    // }
}