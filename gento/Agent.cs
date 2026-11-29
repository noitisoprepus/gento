using Microsoft.Extensions.AI;
using OllamaSharp;
using Spectre.Console;

namespace gento;

public class Agent
{
    private readonly IChatClient _chatClient;
    // TODO: Make the base URL and model configurable
    private readonly OllamaApiClient.Configuration _chatClientConfig = new OllamaApiClient.Configuration
    {
        Uri = new Uri("http://localhost:11434"),
        Model = "qwen3.5:4b"
    };
    
    public Agent()
    {
        _chatClient = new OllamaApiClient(_chatClientConfig);
    }
    
    public async Task ProcessPromptAsync(string prompt)
    {
        bool goalMet = false;
        int maxIterations = 10; // Limit the number of iterations to prevent infinite loops
        int iterationCount = 0;

        List<ChatMessage> conversationHistory = new List<ChatMessage>
        {
            new(ChatRole.User, prompt)
        };

        while (!goalMet && iterationCount < maxIterations)
        {
            ChatResponse response = await GenerateResponseAsync(conversationHistory);
            conversationHistory.AddRange(response.Messages);

            var contents = response.Messages.SelectMany(message => message.Contents);
            foreach (var thought in contents.OfType<TextReasoningContent>())
            {
                if (!string.IsNullOrWhiteSpace(thought.Text))
                {
                    LogThought(thought.Text);
                }
            }

            if (contents.OfType<FunctionCallContent>().Any())
            {
                // TODO: Execute tool calls and add their results to the conversation history.
                LogAction("Stopped: tool execution is not implemented yet.");
                return;
            }
            else
            {
                // If no tool calls need to be made, we can assume the goal has been met
                goalMet = true;
                LogResponse(response.Text);
            }

            iterationCount++;
        }

        if (!goalMet)
        {
            LogAction("Stopped: agent step limit reached.");
        }
    }

    private Task<ChatResponse> GenerateResponseAsync(List<ChatMessage> conversationHistory)
    {
        return _chatClient.GetResponseAsync(conversationHistory);
    }

    private static void LogAction(string action)
    {
        AnsiConsole.MarkupLine($"[italic gray]{Markup.Escape(action)}[/]");
    }

    private static void LogThought(string thought)
    {
        AnsiConsole.MarkupLine($"[italic gray]Thought: {Markup.Escape(thought)}[/]");
    }

    private static void LogResponse(string response)
    {
        AnsiConsole.WriteLine(response);
    }
}
