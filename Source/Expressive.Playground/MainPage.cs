namespace Expressive.Playground;

public sealed class MainPage : ContentPage
{
    public MainPage()
    {
        Title = "Expressive Playground";
        var result = new Label { HorizontalTextAlignment = TextAlignment.Center };
        SemanticProperties.SetHeadingLevel(result, SemanticHeadingLevel.Level2);
        var verify = new Button { Text = "Run evaluation checks" };
        verify.Clicked += (_, _) =>
        {
            try
            {
                result.Text = PlaygroundChecks.Run();
            }
            catch (Exception error)
            {
                result.Text = error.Message;
            }
            SemanticScreenReader.Default.Announce(result.Text);
        };

        Content = new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Padding = 24,
            Spacing = 16,
            Children = { verify, result }
        };
    }
}
