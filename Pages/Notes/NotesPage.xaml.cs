#nullable enable

namespace MyMauiApp.Pages;

public partial class NotesPage : BasePage
{
    string _fileName = Path.Combine(FileSystem.AppDataDirectory, "notes.txt");
    public NotesPage()
    {
        InitializeComponent();

        if (File.Exists(_fileName))
        {
            Editor.Text = File.ReadAllText(_fileName);
        }

        ThemeSwitch.IsToggled = Application.Current.UserAppTheme == AppTheme.Dark; 

        ThemeSwitch.Toggled += (e, s) =>
        {
            Application.Current.UserAppTheme = s.Value? AppTheme.Dark : AppTheme.Light;
        };
    }

    void OnSaveButtonClicked(object sender, EventArgs e)
    {
        try
        {
            File.WriteAllText(_fileName, Editor.Text);
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Could not save notes: {ex.Message}", "OK");
        }
    }

    void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        if (File.Exists(_fileName))
        {
            File.Delete(_fileName);
        }
        Editor.Text = string.Empty;
    }
}