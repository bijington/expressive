namespace Expressive.Playground;

public sealed class MainPage : ContentPage
{
    public MainPage()
    {
        Title = "Expressive Playground";
        var heading = new Label { Text = "Order calculator", FontSize = 28, FontAttributes = FontAttributes.Bold };
        SemanticProperties.SetHeadingLevel(heading, SemanticHeadingLevel.Level1);
        var formula = new Editor { AutoSize = EditorAutoSizeOption.TextChanges, MinimumHeightRequest = 88, MaxLength = 512 };
        var price = new Entry { Keyboard = Keyboard.Numeric };
        var quantity = new Entry { Keyboard = Keyboard.Numeric };
        var discounted = new Switch();
        SemanticProperties.SetDescription(discounted, "Discounted");
        SemanticProperties.SetHint(formula, "Expression");
        SemanticProperties.SetHint(price, "Unit price");
        SemanticProperties.SetHint(quantity, "Quantity");
        var result = new Label { FontSize = 18 };
        var calculate = new Button { Text = "Evaluate" };
        var reset = new Button { Text = "Reset example" };
        var verify = new Button { Text = "Run evaluation checks" };

        void Reset()
        {
            formula.Text = PlaygroundChecks.Total;
            price.Text = "10";
            quantity.Text = "3";
            discounted.IsToggled = true;
            result.Text = string.Empty;
        }

        void Show(Func<string> action)
        {
            try
            {
                result.Text = action();
            }
            catch (Exception error)
            {
                result.Text = error.GetBaseException().Message;
            }

            SemanticScreenReader.Default.Announce(result.Text);
        }

        calculate.Clicked += (_, _) => Show(() => PlaygroundChecks.Evaluate(
            formula.Text ?? "", price.Text ?? "", quantity.Text ?? "", discounted.IsToggled));
        reset.Clicked += (_, _) => Reset();
        verify.Clicked += (_, _) => Show(PlaygroundChecks.Run);
        Reset();

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                MaximumWidthRequest = 640,
                Padding = 24,
                Spacing = 12,
                Children =
                {
                    heading,
                    new Label { Text = "Expression" }, formula,
                    new Label { Text = "Available variables: [Price], [Quantity], [Discounted], [Ordered]" },
                    new Label { Text = "Unit price" }, price,
                    new Label { Text = "Quantity" }, quantity,
                    new HorizontalStackLayout
                    {
                        Spacing = 12,
                        Children = { new Label { Text = "Discounted", VerticalOptions = LayoutOptions.Center }, discounted }
                    },
                    calculate, result, reset, verify
                }
            }
        };
    }
}
