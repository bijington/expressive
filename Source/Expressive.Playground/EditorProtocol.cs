using Expressive.Editor;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Expressive.Playground;

internal sealed record Edit(int Id, string Text, int Caret);
internal sealed record Highlight(int Id, Assistance Assistance);

[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
[JsonSerializable(typeof(IReadOnlyDictionary<string, EditorHelp>), TypeInfoPropertyName = "Help")]
[JsonSerializable(typeof(Edit))]
[JsonSerializable(typeof(Highlight))]
internal partial class EditorJson : JsonSerializerContext;
