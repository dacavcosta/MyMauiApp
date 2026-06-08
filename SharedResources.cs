namespace MyMauiApp;

public static class SharedResources
{
    public static readonly Color FontColor = Colors.BlueViolet;
    public static readonly Color ComponentBackgroundColor = Colors.Violet;

    public static readonly Color FontColorHighContrast = Colors.Violet;
    public static readonly Color ComponentBackgroundColorHighContrast = Colors.BlueViolet;

    public static readonly Color BackgroundColor = Colors.White;
    public static readonly Color BackgroundColorHighContrast = Colors.Black;

    public enum RoundTip
    {
        None,
        Up,
        Down
    }

    public enum PresetTip
    {
        Normal,
        Generous  
    }
}