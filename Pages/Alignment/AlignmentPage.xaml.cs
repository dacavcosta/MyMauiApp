namespace MyMauiApp.Pages;

public partial class AlignmentPage : BasePage
{
    public AlignmentPage()
    {
        InitializeComponent();
    }

    void OnButtonClicked(object sender, EventArgs e)
    {
        if(sender is Button button)
        {
            string alignment = (sender as Button).Text;
            var parent = button.Parent;
            if(parent == HorizontalStack)
            {
                target.HorizontalOptions = alignment switch
                {
                    "Start" => LayoutOptions.Start,
                    "Center" => LayoutOptions.Center,
                    "End" => LayoutOptions.End,
                    "Fill" => LayoutOptions.Fill,
                    _ => target.HorizontalOptions
                };
                
                return;
            }
            
            if (parent == VerticalStack)
            {
                target.VerticalOptions = alignment switch
                {
                    "Start" => LayoutOptions.Start,
                    "Center" => LayoutOptions.Center,
                    "End" => LayoutOptions.End,
                    "Fill" => LayoutOptions.Fill,
                    _ => target.VerticalOptions
                };

                return;
            }
        }
    }
}