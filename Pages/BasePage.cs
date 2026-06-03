namespace MyMauiApp;

public class BasePage :  ContentPage
{
    public bool IsSwipeEnabled { get; set; } = true;
    public BasePage()
    {
        var swipeGesture = new SwipeGestureRecognizer
        {
            Direction = SwipeDirection.Left
        };

        swipeGesture.Swiped += OnSwiped;

        this.Loaded += (sender, e) =>
        {
            if (this.Content != null)
            {
                if (!this.Content.GestureRecognizers.Contains(swipeGesture))
                {
                    this.Content.GestureRecognizers.Add(swipeGesture);
                }
            }
        };
    }

    private void OnSwiped(object sender, SwipedEventArgs e)
    {
        if (!IsSwipeEnabled) return;

        Shell.Current.GoToAsync("..");
    }
}