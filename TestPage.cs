namespace MyMauiApp;
public partial class TestPage : ContentPage
{
    int count = 0;
    Button myButton;
    string currentCountText => $"Current count: {count}";
    public TestPage()
    {
        var myScrollView = new ScrollView();
        var myStackLayout = new StackLayout();
        
        myScrollView.Content = myStackLayout;

        Label counterLabel = new Label
        {
            Text = "This is a lot zoado",
            FontSize = 18,
            FontAttributes = FontAttributes.Bold,
            HorizontalOptions = LayoutOptions.Center,
        };
        myStackLayout.Children.Add(counterLabel);

        myButton = new Button
        {
            Text = "Click me",
            HorizontalOptions = LayoutOptions.Center,
        };

        myButton.Clicked += OnButtonClicked;

        myStackLayout.Children.Add(myButton);
        this.Content = myScrollView;
    }

    private void OnButtonClicked(object sender, EventArgs args)
    {
        count++;
        myButton.Text = currentCountText;
        //SemanticScreenReader.Announce("This lixo is a bosta");
    }
}