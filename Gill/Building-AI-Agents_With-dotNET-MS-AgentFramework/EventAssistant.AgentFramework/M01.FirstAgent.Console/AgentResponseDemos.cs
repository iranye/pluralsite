using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace FirstAgent;

public static class AgentResponseDemos
{
    public static async Task InspectResponseAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(name: "EventAssistant", instructions: FirstAgentDemos.Instructions);
        AgentResponse response = await agent.RunAsync(FirstAgentDemos.EventBrief,
            cancellationToken: cancellationToken);

        Console.WriteLine($"Combined text:\n{response.Text}");
        Console.WriteLine($"\nMessages: {response.Messages.Count}");
        foreach (ChatMessage message in response.Messages)
        {
            Console.WriteLine($"Role: {message.Role}; content items: {message.Contents.Count}");
            foreach (AIContent content in message.Contents)
            {
                Console.WriteLine($"  Content type: {content.GetType().Name}");
                if (content is TextContent text)
                {
                    Console.WriteLine($"  Text: {text.Text}");
                }
            }
        }

        if (response.Usage is { } usage)
        {
            Console.WriteLine($"Input tokens: {usage.InputTokenCount?.ToString() ?? "not reported"}");
            Console.WriteLine($"Output tokens: {usage.OutputTokenCount?.ToString() ?? "not reported"}");
        }
        else
        {
            Console.WriteLine("Token usage was not reported by this provider.");
        }
    }

    public static async Task StreamTextAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(name: "EventAssistant", instructions: FirstAgentDemos.Instructions);

        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(FirstAgentDemos.EventBrief,
            cancellationToken: cancellationToken))
        {
            Console.Write(update.Text);
        }

        Console.WriteLine();
    }

    public static async Task InspectStreamingUpdatesAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(name: "EventAssistant", instructions: FirstAgentDemos.Instructions);

        int updateNumber = 0;
        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(FirstAgentDemos.EventBrief,
            cancellationToken: cancellationToken))
        {
            Console.WriteLine($"\nUpdate {++updateNumber}; role: {update.Role?.ToString() ?? "not supplied"}");
            Console.WriteLine($"Text fragment: [{update.Text}]");
            foreach (AIContent content in update.Contents)
            {
                Console.WriteLine($"Content type: {content.GetType().Name}");
                if (content is UsageContent usage)
                {
                    Console.WriteLine($"Output tokens: {usage.Details.OutputTokenCount?.ToString() ?? "not reported"}");
                }
            }
        }
    }

    public static async Task CancelLongResponseAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(name: "EventAssistant", instructions: FirstAgentDemos.Instructions);
        const string prompt = """
            Draft a detailed facilitator guide for a one-day company planning event in Antwerp for 40 people.
            Include ten sections with activities, timing, and facilitator notes. Do not make any bookings.
            """;

        Console.WriteLine("Press Ctrl+C after the first text appears to cancel this run.");
        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(prompt,
            cancellationToken: cancellationToken))
        {
            Console.Write(update.Text);
        }

        Console.WriteLine();
    }
}
