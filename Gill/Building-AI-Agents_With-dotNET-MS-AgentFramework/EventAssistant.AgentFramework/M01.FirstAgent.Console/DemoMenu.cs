namespace FirstAgent;

public static class DemoMenu
{
    public static (string Demo, string? Input)? ReadSelection(TextReader input, TextWriter output)
    {
        while (true)
        {
            output.WriteLine("""

                First agent demos
                1. Run a minimal agent
                2. Configure an agent and run independent requests
                3. Send an explicit chat message
                4. Enter your own event brief
                5. Inspect a completed response
                6. Stream response text
                7. Inspect streaming updates
                8. Cancel a longer response
                9. Compare agent defaults and per-run options
                10. Supply a conversation as multiple messages
                0. Exit
                """);
            output.Write("Choose a demo: ");
            string? choice = input.ReadLine()?.Trim();
            if (choice is null or "0") return null;

            string? demo = choice switch
            {
                "1" => "minimal",
                "2" => "configured",
                "3" => "message",
                "4" => "input",
                "5" => "inspect",
                "6" => "stream",
                "7" => "updates",
                "8" => "cancel",
                "9" => "options",
                "10" => "messages",
                _ => null
            };

            if (demo is null)
            {
                output.WriteLine("Enter a number from 0 to 10.");
                continue;
            }

            if (demo != "input") return (demo, null);

            output.Write("Event brief: ");
            string? brief = input.ReadLine();
            if (brief is null) return null;
            if (!string.IsNullOrWhiteSpace(brief)) return (demo, brief);
            output.WriteLine("Please enter an event brief. No request was sent.");
        }
    }
}
