using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace FirstAgent;

public static class FirstAgentDemos
{
    public const string EventBrief = """
        Suggest an agenda for a one-day company planning event in Antwerp for 40 people.
        Give at most six agenda items and one assumption. Keep it under 180 words.
        """;

    public const string Instructions = """
        You help an internal events team plan company events.
        Give practical, concise suggestions and state important assumptions.
        You do not have access to venue availability, approved budgets, or booking systems.
        Do not invent availability, claim a budget is approved, or say you have made a booking.
        """;

    public static async Task RunMinimalAgentAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent();

        AgentResponse response = await agent.RunAsync(EventBrief, cancellationToken: cancellationToken);

        Console.WriteLine(response.Text);
    }

    public static async Task RunConfiguredAgentAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(
            name: "EventAssistant",
            description: "Helps an internal events team draft company event plans.",
            instructions: Instructions);

        // Equivalent constructor: new ChatClientAgent(chatClient, name: "EventAssistant",
        //     description: "Helps an internal events team draft company event plans.", instructions: Instructions).
        // Both create a ChatClientAgent; the configured IChatClient determines the provider API.

        Console.WriteLine($"Agent: {agent.Name}");
        Console.WriteLine($"Description: {agent.Description}");
        Console.WriteLine($"Instructions: {agent.Instructions}");

        AgentResponse agenda = await agent.RunAsync(EventBrief, cancellationToken: cancellationToken);
        Console.WriteLine($"\nAgenda:\n{agenda.Text}");

        // Reuse the agent configuration, not a conversation. This request supplies its own facts.
        AgentResponse invitation = await agent.RunAsync(
            "Draft an invitation for a one-day company planning event in Antwerp for 40 people. " +
            "Use placeholders for the date and venue. Keep it under 75 words.",
            cancellationToken: cancellationToken);
        Console.WriteLine($"\nInvitation:\n{invitation.Text}");
    }

    public static async Task RunWithMessageAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(name: "EventAssistant", instructions: Instructions);

        ChatMessage request = new(ChatRole.User, EventBrief);
        Console.WriteLine($"Request role: {request.Role}");
        Console.WriteLine($"Request text: {request.Text}");

        AgentResponse response = await agent.RunAsync(request, cancellationToken: cancellationToken);
        Console.WriteLine(response.Text);
    }

    public static async Task RunWithOptionsAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "EventAssistant",
            ChatOptions = new ChatOptions { Instructions = Instructions, MaxOutputTokens = 400 }
        });

        Console.WriteLine("Agent default: up to 400 output tokens.");
        AgentResponse first = await agent.RunAsync(EventBrief, cancellationToken: cancellationToken);
        Console.WriteLine(first.Text);

        ChatClientAgentRunOptions options = new(new ChatOptions { MaxOutputTokens = 100 });
        Console.WriteLine("\nThis request only: up to 100 output tokens. The answer may be cut short.");
        AgentResponse limited = await agent.RunAsync(EventBrief, options: options,
            cancellationToken: cancellationToken);
        Console.WriteLine(limited.Text);

        Console.WriteLine("\nWithout the override: back to the 400-token default.");
        AgentResponse next = await agent.RunAsync(EventBrief, cancellationToken: cancellationToken);
        Console.WriteLine(next.Text);
    }

    public static async Task RunWithMessagesAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatClientAgent agent = chatClient.AsAIAgent(name: "EventAssistant", instructions: Instructions);

        // A supplied example exchange, not a response generated in an earlier run.
        List<ChatMessage> messages =
        [
            new(ChatRole.User, "We are planning a company event in Antwerp for 40 people."),
            new(ChatRole.Assistant, "We could use the morning for planning and the afternoon for team activities."),
            new(ChatRole.User, "Suggest two activities for that afternoon. Keep it under 100 words.")
        ];

        Console.WriteLine("Supplied conversation:");
        foreach (ChatMessage message in messages)
        {
            Console.WriteLine($"{message.Role}: {message.Text}");
        }

        AgentResponse response = await agent.RunAsync(messages, cancellationToken: cancellationToken);
        Console.WriteLine($"\nNew response:\n{response.Text}");
    }

    public static async Task RunWithUserInputAsync(IChatClient chatClient, string eventBrief,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventBrief);
        ChatClientAgent agent = chatClient.AsAIAgent(name: "EventAssistant", instructions: Instructions);

        // User input stays in a user message; it does not become the agent's instructions.
        ChatMessage request = new(ChatRole.User, eventBrief);
        AgentResponse response = await agent.RunAsync(request, cancellationToken: cancellationToken);

        Console.WriteLine(response.Text);
    }
}
