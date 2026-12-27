using Expressive;
using Expressive.Editor;
using Expressive.Playground;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Text.Json.Serialization;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("browser")]

namespace Expressive.Web;

internal static partial class Program
{
    private static readonly Context Context = new(ExpressiveOptions.None);
    private static readonly FormulaSession Session = new(Context);
    private static FormulaLanguage language = new(Context, []);

    private static void Main()
    {
    }

    [JSExport]
    internal static string Example() => JsonSerializer.Serialize(Variable.Example(), WebJson.Default.VariableArray);

    [JSExport]
    internal static string Help() => JsonSerializer.Serialize(language.Help, WebJson.Default.Help);

    [JSExport]
    internal static string Types() => JsonSerializer.Serialize(Variable.Types, WebJson.Default.StringArray);

    [JSExport]
    internal static void SetNames(string json)
    {
        var names = JsonSerializer.Deserialize(json, WebJson.Default.StringArray)!;
        language = new FormulaLanguage(Context, names.Where(n => n.Length > 0));
    }

    [JSExport]
    internal static string Assist(string text, int caret)
    {
        return JsonSerializer.Serialize(language.Assist(text, caret), WebJson.Default.Assistance);
    }

    [JSExport]
    internal static string Evaluate(string text, string variables)
    {
        try
        {
            var inputs = JsonSerializer.Deserialize(variables, WebJson.Default.VariableArray)!;
            return Session.Evaluate(text, inputs);
        }
        catch (Exception error)
        {
            return error.GetBaseException().Message;
        }
    }
}

[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
[JsonSerializable(typeof(Variable[]))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(IReadOnlyDictionary<string, EditorHelp>), TypeInfoPropertyName = "Help")]
[JsonSerializable(typeof(Assistance))]
internal partial class WebJson : JsonSerializerContext;
