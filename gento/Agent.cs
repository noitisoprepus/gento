using Microsoft.Extensions.AI;
using OllamaSharp;

namespace gento;

public class Agent
{
    private readonly IChatClient _chatClient;

    public Agent(OllamaApiClientOptions options)
    {
        _chatClient = new OllamaApiClient(new Uri(options.BaseUrl), options.Model);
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
                    AgentConsole.LogThought(thought.Text);
                }
            }

            if (contents.OfType<FunctionCallContent>().Any())
            {
                // TODO: Execute tool calls and add their results to the conversation history.
                AgentConsole.LogAction("Stopped: tool execution is not implemented yet.");
                return;
            }
            else
            {
                // If no tool calls need to be made, we can assume the goal has been met
                goalMet = true;
                AgentConsole.LogResponse(response.Text);
            }

            iterationCount++;
        }

        if (!goalMet)
        {
            AgentConsole.LogAction("Stopped: agent step limit reached.");
        }
    }

    private Task<ChatResponse> GenerateResponseAsync(List<ChatMessage> conversationHistory)
    {
        return _chatClient.GetResponseAsync(conversationHistory);
    }
}
