namespace MyMauiApp.Pages;

public class BasePage : ContentPage
{
    public bool IsSwipeEnabled { get; set; } = true;

    public BasePage()
    {
        // O ControlTemplate define a casca global da página de forma limpa
        this.ControlTemplate = new ControlTemplate(() =>
        {
            var mainGrid = new Grid();

            // 1. O ContentPresenter é onde o XAML da sua página filha (ex: MoviesListPage)
            // vai se renderizar automaticamente, sem quebrarmos o ciclo de vida dela.
            var contentPresenter = new ContentPresenter();
            mainGrid.Children.Add(contentPresenter);

            // 2. Sensor invisível na borda esquerda (Arrastar para a DIREITA para voltar)
            // Aumentei para 25 de largura para ficar fácil de acertar com o mouse no emulador
            var rightEdgeSensor = new BoxView
            {
                WidthRequest = 25, 
                HorizontalOptions = LayoutOptions.End,
                BackgroundColor = Colors.Transparent,
                Color = Colors.Transparent
            };

            var swipeGesture = new SwipeGestureRecognizer { Direction = SwipeDirection.Left };
            swipeGesture.Swiped += OnBackSwiped;
            rightEdgeSensor.GestureRecognizers.Add(swipeGesture);

            mainGrid.Children.Add(rightEdgeSensor);

            return mainGrid;
        });
    }

    private void OnBackSwiped(object sender, SwipedEventArgs e)
    {
        if (!IsSwipeEnabled) return;

        // Verifica se há telas para voltar antes de dar o comando
        if (Shell.Current.Navigation.NavigationStack.Count > 1)
        {
            Shell.Current.GoToAsync("..");
        }
    }
}

// public class BasePage :  ContentPage
// {
//     public bool IsSwipeEnabled { get; set; } = true;
//     public BasePage()
//     {
//         // var swipeGesture = new SwipeGestureRecognizer
//         // {
//         //     Direction = SwipeDirection.Left
//         // };

//         // swipeGesture.Swiped += OnSwiped;

//         // this.Loaded += (sender, e) =>
//         // {
//         //     if (this.Content != null)
//         //     {
//         //         if (!this.Content.GestureRecognizers.Contains(swipeGesture))
//         //         {
//         //             this.Content.GestureRecognizers.Add(swipeGesture);
//         //         }
//         //     }
//         // };
//     }

//     private void OnSwiped(object sender, SwipedEventArgs e)
//     {
//         if (!IsSwipeEnabled) return;

//         Shell.Current.GoToAsync("..");
//     }
// }