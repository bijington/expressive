namespace Expressive.Playground;

public sealed class MainPage : ContentPage
{
    public MainPage(Context context)
    {
        Title = "Expressive Playground";
        var heading = new Label { Text = "Expression playground", FontSize = 28, FontAttributes = FontAttributes.Bold };
        SemanticProperties.SetHeadingLevel(heading, SemanticHeadingLevel.Level1);
        var formula = new FormulaEditor(context);
        var rows = new VerticalStackLayout { Spacing = 16 };
        var add = new Button { Text = "+ Add variable" };
        SemanticProperties.SetHint(formula, "Expression");
        var result = new Label { FontSize = 18 };
        var calculate = new Button { Text = "Evaluate" };
        var reset = new Button { Text = "Reset example" };
        var verify = new Button { Text = "Run evaluation checks" };

        var warning = new Label { FontSize = 15 };
        var timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(300);
        timer.IsRepeating = false;
        var session = new FormulaSession(context);

        IEnumerable<Variable> Inputs() => rows.Children.Cast<VariableRow>().Select(row => row.Input);

        void NamesChanged()
        {
            formula.SetVariables(Inputs().Select(input => input.Name));
            Schedule();
        }

        void AddRow(Variable input)
        {
            rows.Children.Add(new VariableRow(input, NamesChanged, Schedule, row =>
            {
                rows.Children.Remove(row);
                NamesChanged();
            }));
        }

        void Reset()
        {
            formula.Reset();
            rows.Children.Clear();
            foreach (var variable in Variable.Example())
            {
                AddRow(variable);
            }
            NamesChanged();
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

        string Calculate() => session.Evaluate(formula.Text, Inputs());
        timer.Tick += (_, _) => Show(Calculate, false);
        formula.Edited += (_, _) => Schedule();
        add.Clicked += (_, _) =>
        {
            AddRow(new Variable("", "Decimal", ""));
            NamesChanged();
        };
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
                    calculate, result,
                    new Label { Text = "Try Scale([Quantity]) ** 4. Scale doubles its input and ** doubles the product." },
                    new Label { Text = "Variables", FontSize = 21, FontAttributes = FontAttributes.Bold },
                    new Label { Text = "Enter the exact variable name. Type [ in the expression for suggestions." },
                    rows, add, reset, verify
                }
            }
        };
    }
}
