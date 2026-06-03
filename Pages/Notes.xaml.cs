#nullable enable

namespace MyMauiApp;

public partial class Notes : BasePage
{
    string _fileName = Path.Combine(FileSystem.AppDataDirectory, "notes.txt");
    public Notes()
    {
        InitializeComponent();

        if (File.Exists(_fileName))
        {
            Editor.Text = File.ReadAllText(_fileName);
        }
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