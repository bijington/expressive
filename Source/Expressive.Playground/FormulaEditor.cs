using Expressive.Editor;
using System.Text.Json;

namespace Expressive.Playground;

internal sealed class FormulaEditor : HybridWebView
{
    private readonly Context context;
    private FormulaLanguage language;
    private bool ready;
    private int lastId = -1;

    internal event EventHandler? Edited;
    internal Issue? Problem
    {
        get; private set;
    }

    internal string Text { get; private set; } = PlaygroundChecks.Total;

    internal FormulaEditor(Context context)
    {
        this.context = context;
        this.language = new FormulaLanguage(this.context, []);
        HeightRequest = 268;
        HybridRoot = "wwwroot";
        DefaultFile = "index.html";
        RawMessageReceived += (_, args) =>
        {
            if (args.Message == "ready")
            {
                this.ready = true;
                this.lastId = -1;
                SendRawMessage("help:" + JsonSerializer.Serialize(this.language.Help, EditorJson.Default.Help));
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

    internal void SetVariables(IEnumerable<string> names)
    {
        this.language = new FormulaLanguage(this.context, names.Where(n => n.Length > 0));
        Problem = this.language.Assist(Text, Text.Length).Issues.FirstOrDefault();
        if (this.ready)
        {
            SendRawMessage("refresh");
        }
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
