namespace Expressive.Playground;

public sealed class MainPage : ContentPage
{
    public MainPage()
    {
        Title = "Expressive Playground";
        var heading = new Label { Text = "Order calculator", FontSize = 28, FontAttributes = FontAttributes.Bold };
        SemanticProperties.SetHeadingLevel(heading, SemanticHeadingLevel.Level1);
        var formula = new FormulaEditor();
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

        var warning = new Label { FontSize = 15 };
        var timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(300);
        timer.IsRepeating = false;
        var session = new PlaygroundChecks.Session();

        void Reset()
        {
            formula.Reset();
            price.Text = "10";
            quantity.Text = "3";
            discounted.IsToggled = true;
            Schedule();
        }

        void Schedule()
        {
            timer.Stop();
            warning.Text = formula.Problem is { } problem
                ? $"Character {problem.Start + 1} · {problem.Message}" : string.Empty;
            result.Text = string.Empty;
            if (formula.Problem?.Incomplete != true && !string.IsNullOrWhiteSpace(formula.Text))
            {
                timer.Start();
            }
        }

        void Show(Func<string> action, bool announce = true)
        {
            try
            {
                result.Text = action();
            }
            catch (Exception error)
            {
                result.Text = error.GetBaseException().Message;
            }

            if (announce)
            {
                SemanticScreenReader.Default.Announce(result.Text);
            }
        }

        string Calculate() => session.Evaluate(formula.Text, price.Text ?? "", quantity.Text ?? "", discounted.IsToggled);
        timer.Tick += (_, _) => Show(Calculate, false);
        formula.Edited += (_, _) => Schedule();
        price.TextChanged += (_, _) => Schedule();
        quantity.TextChanged += (_, _) => Schedule();
        discounted.Toggled += (_, _) => Schedule();
        Disappearing += (_, _) => timer.Stop();
        calculate.Clicked += (_, _) => { timer.Stop(); Show(Calculate); };
        reset.Clicked += (_, _) => Reset();
        verify.Clicked += (_, _) => { timer.Stop(); Show(PlaygroundChecks.Run); };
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
                    new Label { Text = "Expression" }, formula, warning,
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
