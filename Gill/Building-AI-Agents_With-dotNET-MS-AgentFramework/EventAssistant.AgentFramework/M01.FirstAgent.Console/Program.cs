using System.ClientModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using FirstAgent;
using Microsoft.Extensions.AI;

const string usage = """
    Usage: dotnet run -- [minimal|configured|message|input "event brief"|inspect|stream|updates|cancel|options|messages]
    No argument opens the demo menu. --stream is also accepted. --help shows this list.
    Each selection runs only that example; configured makes two requests and options makes three.
    """;

if (args is ["--help"])
{
    Console.WriteLine(usage);
    return 0;
}

bool showMenu = args.Length == 0;
string demo = showMenu ? "minimal" : args[0];
if (demo == "--stream") demo = "stream";
if (demo is not ("minimal" or "configured" or "message" or "input" or "inspect" or "stream" or "updates" or "cancel" or "options" or "messages")
    || (demo == "input" ? args.Length != 2 || string.IsNullOrWhiteSpace(args[1]) : args.Length > 1))
{
    Console.Error.WriteLine(usage);
    return 1;
}

string? endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT");
string? deployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT");
if (string.IsNullOrWhiteSpace(endpoint))
{
    Console.Error.WriteLine("Set AZURE_OPENAI_ENDPOINT in the run configuration.");
    return 1;
}

if (!Uri.TryCreate(endpoint, UriKind.Absolute, out Uri? endpointUri)
    || endpointUri.Scheme != Uri.UriSchemeHttps
    || endpointUri.AbsolutePath != "/"
    || !string.IsNullOrEmpty(endpointUri.Query)
    || !string.IsNullOrEmpty(endpointUri.Fragment)
    || !string.IsNullOrEmpty(endpointUri.UserInfo))
{
    Console.Error.WriteLine("AZURE_OPENAI_ENDPOINT must be an HTTPS root URL, such as https://your-resource.openai.azure.com/.");
    return 1;
}

if (string.IsNullOrWhiteSpace(deployment))
{
    Console.Error.WriteLine("Set AZURE_OPENAI_DEPLOYMENT to your deployment name in the run configuration.");
    return 1;
}

Console.WriteLine($"Deployment: {deployment}");

using IChatClient chatClient = new AzureOpenAIClient(endpointUri, new DefaultAzureCredential())
    .GetChatClient(deployment)
    .AsIChatClient();

if (!showMenu)
{
    return await RunDemoAsync(demo, demo == "input" ? args[1] : null);
}

while (DemoMenu.ReadSelection(Console.In, Console.Out) is { } selection)
{
    await RunDemoAsync(selection.Demo, selection.Input);
}

return 0;

async Task<int> RunDemoAsync(string selectedDemo, string? eventBrief)
{
    // Each selection gets a fresh timeout; time spent in the menu does not count.
    using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(60));
    using CancellationTokenSource cancellation = CancellationTokenSource.CreateLinkedTokenSource(timeout.Token);
    ConsoleCancelEventHandler cancelHandler = (_, e) =>
    {
        e.Cancel = true;
        cancellation.Cancel();
    };
    Console.CancelKeyPress += cancelHandler;

    try
    {
        switch (selectedDemo)
        {
            case "minimal":
                await FirstAgentDemos.RunMinimalAgentAsync(chatClient, cancellation.Token);
                break;
            case "configured":
                await FirstAgentDemos.RunConfiguredAgentAsync(chatClient, cancellation.Token);
                break;
            case "message":
                await FirstAgentDemos.RunWithMessageAsync(chatClient, cancellation.Token);
                break;
            case "input":
                await FirstAgentDemos.RunWithUserInputAsync(chatClient, eventBrief!, cancellation.Token);
                break;
            case "options":
                await FirstAgentDemos.RunWithOptionsAsync(chatClient, cancellation.Token);
                break;
            case "messages":
                await FirstAgentDemos.RunWithMessagesAsync(chatClient, cancellation.Token);
                break;
            case "inspect":
                await AgentResponseDemos.InspectResponseAsync(chatClient, cancellation.Token);
                break;
            case "stream":
                await AgentResponseDemos.StreamTextAsync(chatClient, cancellation.Token);
                break;
            case "updates":
                await AgentResponseDemos.InspectStreamingUpdatesAsync(chatClient, cancellation.Token);
                break;
            case "cancel":
                await AgentResponseDemos.CancelLongResponseAsync(chatClient, cancellation.Token);
                break;
        }

        return 0;
    }
    catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
    {
        Console.WriteLine();
        Console.Error.WriteLine(timeout.IsCancellationRequested
            ? "Run timed out after 60 seconds. Output may be incomplete."
            : "Run cancelled. Output may be incomplete.");
        return 2;
    }
    catch (AuthenticationFailedException)
    {
        Console.Error.WriteLine("Azure sign-in failed. Run az login or check your configured credential.");
        return 1;
    }
    catch (ClientResultException ex)
    {
        Console.Error.WriteLine(ex.Status switch
        {
            401 => "Azure request rejected (401). Check your credential and endpoint.",
            403 => "Azure access denied (403). Check your identity's access to the deployment.",
            404 => "Azure resource not found (404). Check the endpoint and deployment name.",
            429 => "Azure request limited (429). Wait and retry; check quota if it persists.",
            >= 500 => $"Azure service error ({ex.Status}). Try again later.",
            <= 0 => "Could not reach Azure. Check your connection and endpoint.",
            _ => $"Azure request failed ({ex.Status}). Check the request and model support."
        });
        return 1;
    }
    catch (HttpRequestException)
    {
        Console.Error.WriteLine("Could not reach Azure. Check your connection and endpoint.");
        return 1;
    }
    catch (OperationCanceledException)
    {
        Console.Error.WriteLine("The model request stopped before completion. Try again.");
        return 1;
    }
    finally
    {
        Console.CancelKeyPress -= cancelHandler;
    }
}
