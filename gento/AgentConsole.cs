using Spectre.Console;

namespace gento;

internal static class AgentConsole
{
    internal static void LogAction(string action)
    {
        AnsiConsole.MarkupLine($"[italic gray]{Markup.Escape(action)}[/]");
    }

    internal static void LogThought(string thought)
    {
        AnsiConsole.MarkupLine($"[italic gray]Thought: {Markup.Escape(thought)}[/]");
    }

    internal static void LogResponse(string response)
    {
        AnsiConsole.WriteLine(response);
    }
}
