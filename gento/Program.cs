using gento;
using Spectre.Console;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        AnsiConsole.MarkupLine("[bold gold1]gento[/] - A minimal AI agent for Ollama models");

        var settingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "gento", "settings.json");
        OllamaApiClientOptions options = SettingsSetup.LoadSettings(settingsPath);

        AnsiConsole.MarkupLine("Welcome! What would you like to do today?");
        var userPrompt = AnsiConsole.Ask<string>("");

        var agent = new Agent(options);
        await agent.ProcessPromptAsync(userPrompt);
        return 0;
    }
}
