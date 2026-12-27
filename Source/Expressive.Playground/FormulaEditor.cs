using Expressive.Editor;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Expressive.Playground;

internal sealed class FormulaEditor : HybridWebView
{
    private readonly FormulaLanguage language = new(new Context(ExpressiveOptions.None),
        new[] { "Price", "Quantity", "Discounted", "Ordered" });
    private bool ready;
    private int lastId = -1;

    internal event EventHandler? Edited;
    internal Issue? Problem
    {
        get; private set;
    }

    internal string Text { get; private set; } = PlaygroundChecks.Total;

    internal FormulaEditor()
    {
        HeightRequest = 210;
        HybridRoot = "wwwroot";
        DefaultFile = "index.html";
        RawMessageReceived += (_, args) =>
        {
            if (args.Message == "ready")
            {
                this.ready = true;
                this.lastId = -1;
                SendRawMessage("set:" + Text);
                return;
            }

            if (args.Message is not { Length: <= 4096 } message)
            {
                return;
            }
            Edit? edit;
            try
            {
                edit = JsonSerializer.Deserialize(message, EditorJson.Default.Edit);
            }
            catch (JsonException) { return; }
            if (edit?.Text is not { Length: <= 512 } input || (uint)edit.Caret > input.Length)
            {
                return;
            }
            if (edit.Id <= this.lastId)
            {
                return;
            }
            this.lastId = edit.Id;
            bool changed = Text != input;
            Text = input;
            var view = new Highlight(edit.Id, this.language.Assist(input, edit.Caret));
            Problem = view.Assistance.Issues.FirstOrDefault();
            if (changed)
            {
                Edited?.Invoke(this, EventArgs.Empty);
            }
            SendRawMessage(JsonSerializer.Serialize(view, EditorJson.Default.Highlight));
        };
    }

    internal void Reset()
    {
        Problem = null;
        Text = PlaygroundChecks.Total;
        if (this.ready)
        {
            SendRawMessage("set:" + Text);
        }
    }
}

internal sealed record Edit(int Id, string Text, int Caret);
internal sealed record Highlight(int Id, Assistance Assistance);

[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
[JsonSerializable(typeof(Edit))]
[JsonSerializable(typeof(Highlight))]
internal partial class EditorJson : JsonSerializerContext;
