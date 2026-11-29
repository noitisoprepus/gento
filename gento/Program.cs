using gento;
using Spectre.Console;

public class Program
{
    public static async Task Main(string[] args)
    {
        AnsiConsole.MarkupLine("[bold gold1]gento[/] - A minimal AI agent for Ollama models");

        // If setup is not complete, run setup

        var userName = AnsiConsole.Ask<string>("What should I call you?");

        // Ask user what they want to do (prompt)
        AnsiConsole.MarkupLine($"Welcome, {userName}! What would you like to do today?");
        var userPrompt = AnsiConsole.Ask<string>("");

        var agent = new Agent();
        await agent.ProcessPromptAsync(userPrompt);
    }
}