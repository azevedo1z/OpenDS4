using System.Text.Json;
using System.Text.Json.Serialization;
using OpenDS4.Core.Lighting;

namespace OpenDS4.Core.Settings;

public sealed class SettingsStore(string path)
{
    /// <summary>A missing or damaged file gives the default settings, so the app always starts.</summary>
    public AppSettings Load()
    {
        try
        {
            using var file = File.OpenRead(path);
            return JsonSerializer.Deserialize(file, SettingsJson.Default.AppSettings) ?? new();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            return new();
        }
    }

    /// <summary>Replaces the file in one step, so a power cut never leaves half a file.</summary>
    public void Save(AppSettings settings)
    {
        string temporary = path + ".tmp";
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(temporary, JsonSerializer.SerializeToUtf8Bytes(settings, SettingsJson.Default.AppSettings));
        File.Move(temporary, path, overwrite: true);
    }
}

[JsonSourceGenerationOptions(
    WriteIndented = true,
    UseStringEnumConverter = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    Converters = [typeof(LightColorConverter)])]
[JsonSerializable(typeof(AppSettings))]
internal sealed partial class SettingsJson : JsonSerializerContext;

internal sealed class LightColorConverter : JsonConverter<LightColor>
{
    public override LightColor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String && LightColor.TryParse(reader.GetString(), out var color)
            ? color
            : throw new JsonException("A color must look like #00FFEE.");

    public override void Write(Utf8JsonWriter writer, LightColor value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
