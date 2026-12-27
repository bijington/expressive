namespace Expressive.Playground;

internal sealed class VariableRow : VerticalStackLayout
{
    private readonly Entry name = new() { Placeholder = "Name", MaxLength = 100, IsSpellCheckEnabled = false, IsTextPredictionEnabled = false };
    private readonly Entry value = new() { Placeholder = "Value" };
    private readonly Picker type = new() { Title = "Type", ItemsSource = Variable.Types };

    internal Variable Input => new(this.name.Text?.Trim() ?? "", this.type.SelectedItem as string ?? "", this.value.Text ?? "");

    internal VariableRow(Variable input, Action namesChanged, Action changed, Action<VariableRow> remove)
    {
        this.name.Text = input.Name;
        this.type.SelectedItem = input.Type;
        this.value.Text = input.Text;
        SemanticProperties.SetHint(this.name, "Variable name without brackets");
        SemanticProperties.SetHint(this.value, "Variable value");
        var delete = new Button { Text = "Remove" };
        delete.Clicked += (_, _) => remove(this);
        void UpdateType()
        {
            this.value.IsEnabled = this.type.SelectedItem as string != "Null";
            this.value.Placeholder = (this.type.SelectedItem as string) switch
            {
                "Bool" => "true or false",
                "Date" => "yyyy-MM-dd",
                "Null" => "null",
                _ => "Value"
            };
        }
        UpdateType();
        this.name.TextChanged += (_, _) => namesChanged();
        this.value.TextChanged += (_, _) => changed();
        this.type.SelectedIndexChanged += (_, _) => { UpdateType(); changed(); };
        var grid = new Grid
        {
            ColumnSpacing = 8,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(new GridLength(105)), new ColumnDefinition(GridLength.Auto) }
        };
        grid.Add(this.name);
        grid.Add(this.type, 1);
        grid.Add(delete, 2);
        Children.Add(grid);
        Children.Add(this.value);
    }
}
