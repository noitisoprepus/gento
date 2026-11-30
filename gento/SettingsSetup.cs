using System.Text.Json;
using Spectre.Console;

namespace gento;

internal static class SettingsSetup
{
    internal static OllamaApiClientOptions LoadSettings(string path)
    {
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (FileNotFoundException)
        {
            return RunSetup(path);
        }
        catch (DirectoryNotFoundException)
        {
            return RunSetup(path);
        }

        var options = JsonSerializer.Deserialize<OllamaApiClientOptions>(json);
        if (options is null || !OllamaApiClientOptions.IsValidBaseUrl(options.BaseUrl)
            || string.IsNullOrWhiteSpace(options.Model))
        {
            throw new JsonException("Invalid Ollama settings.");
        }

        return options;
    }

    private static OllamaApiClientOptions RunSetup(string path)
    {
        AnsiConsole.WriteLine("Ollama setup");
        var baseUrl = AnsiConsole.Prompt(new TextPrompt<string>("Ollama base URL")
            .DefaultValue(OllamaApiClientOptions.DefaultBaseUrl)
            .Validate(value => OllamaApiClientOptions.IsValidBaseUrl(value),
                "Enter an absolute HTTP or HTTPS URL without credentials, a query, or a fragment."));
        var model = AnsiConsole.Prompt(new TextPrompt<string>("Ollama model")
            .DefaultValue(OllamaApiClientOptions.DefaultModel)
            .Validate(value => !string.IsNullOrWhiteSpace(value), "Enter a model name."));

        var options = new OllamaApiClientOptions { BaseUrl = baseUrl.Trim(), Model = model.Trim() };

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(options, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }

        AnsiConsole.WriteLine($"Settings saved to {path}");
        return options;
    }
}
