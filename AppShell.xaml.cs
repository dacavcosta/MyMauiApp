namespace MyMauiApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("PhoneWordTranslator", typeof(PhoneWordTranslator));
    }
}
