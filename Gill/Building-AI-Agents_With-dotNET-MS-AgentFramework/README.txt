Connecting the Event Assistant to Azure OpenAI

Use this guide before running the first demo. You'll deploy a model in
Microsoft Foundry, sign in with the Azure CLI and run the Event Assistant
from your machine. The application uses your Microsoft Entra identity.
You don't need an API key.

If your team already has a deployment, ask for its Azure OpenAI endpoint
and deployment name, then skip to step 2.

Before you start
----------------
You'll need an Azure subscription and permission to deploy a model, or
access to an existing deployment. Azure usage can incur charges. Check
the deployment's pricing before you create it.

Install the latest .NET 10 SDK and the Azure CLI on your machine.
  https://dotnet.microsoft.com/download/dotnet/10.0
  https://learn.microsoft.com/cli/azure/install-azure-cli

Open a terminal in the folder containing EventAssistant.AgentFramework.sln.
Run these commands to check both installations.

  dotnet --version
  az version

If .NET reports that it can't find a compatible SDK, check global.json
in that folder for the SDK version the course project expects.

1. Deploy a model in Microsoft Foundry
--------------------------------------
Open https://ai.azure.com/ and sign in. Select an existing Foundry project
or create one. For a new project, select your subscription, resource group
and region. Make sure the model you want is available in that region.

Open the model catalog and select an Azure OpenAI model that supports
Chat Completions. The Module 1 examples were tested with gpt-5.4-mini.
If it isn't available, choose another compatible model.

Select Deploy. Review the deployment type, capacity and cost. Use the
default settings if they suit your subscription. If you customize the
deployment name, you could use event-assistant. Wait for it to succeed.

Record these two values from the same resource.

  Deployment name
    Copy the exact name shown in the deployment details. For example,
    if you deployed gpt-5.4-mini as event-assistant, the application
    needs event-assistant.

  Azure OpenAI endpoint
    Find the Azure OpenAI endpoint for the resource that hosts the
    deployment. Check the resource's Keys and Endpoint page in the
    Azure portal if needed. Copy only the HTTPS root address.
    Example: https://your-resource.openai.azure.com/

    The console app validates this address. Leave out /openai/v1/,
    /api/projects/..., deployment paths and API version parameters.

2. Check that your account can call the model
---------------------------------------------
In https://portal.azure.com/ open the resource hosting the deployment.
Choose Access control (IAM) and check your access. For the Azure OpenAI
calls in this demo, Cognitive Services OpenAI User is a suitable role.

If you need access, ask the resource administrator to assign that role
to your sign-in account on this resource. An administrator can use
Add > Add role assignment, select the role, select your account under
Members, then choose Review + assign. Allow a few minutes for the
assignment to take effect.

3. Sign in locally
------------------
On Windows, open PowerShell. On macOS or Linux, open Terminal. Use the
same operating system account and environment that will run the app.
For example, if you run the app inside WSL, sign in inside WSL too.

The Azure CLI keeps your sign-in locally. DefaultAzureCredential can
use it to request a token when the app calls Azure OpenAI. You never
need to copy a password, API key or token into the project. If Azure
asks you to sign in again, repeat this command:

  az login

Complete the sign-in using the account from step 2. Select the tenant
and subscription containing your resource. Check the active account:

  az account show --query "{user:user.name, subscription:name, tenant:tenantId}" -o table

If you need to switch subscriptions, replace the example ID below:

  az account list -o table
  az account set --subscription "your-subscription-id"

If your subscription belongs to a different tenant, sign in there first:

  az login --tenant "your-tenant-id"

4. Choose how you will start the app
------------------------------------
The two settings below tell the app where to send requests. Your Azure
sign-in from step 3 determines who is making those requests.

  Name                       Example value
  AZURE_OPENAI_ENDPOINT      https://your-resource.openai.azure.com/
  AZURE_OPENAI_DEPLOYMENT    event-assistant

Replace both examples with your values from step 1. The application reads
environment variables at startup. It does not load a .env file.

Choose one route:
  A. Terminal / .NET CLI on Windows, macOS or Linux
  B. Rider on Windows, macOS or Linux
  C. Visual Studio on Windows

To reuse the settings across projects, see D. You only need to configure
the environment you actually use to launch the app.

A. Terminal / .NET CLI
-----------------------
Open the folder containing EventAssistant.AgentFramework.sln in your
terminal. Use the block for your shell, then run step 5 in that terminal.

Windows - PowerShell

  $env:AZURE_OPENAI_ENDPOINT = "https://your-resource.openai.azure.com/"
  $env:AZURE_OPENAI_DEPLOYMENT = "event-assistant"

Windows - Command Prompt (cmd.exe)

  set "AZURE_OPENAI_ENDPOINT=https://your-resource.openai.azure.com/"
  set "AZURE_OPENAI_DEPLOYMENT=event-assistant"

macOS - zsh / Linux - Bash

  export AZURE_OPENAI_ENDPOINT="https://your-resource.openai.azure.com/"
  export AZURE_OPENAI_DEPLOYMENT="event-assistant"

These commands apply to this terminal and processes started from it.
Setting them in an IDE's terminal does not update the IDE's Run button.

B. Rider - Windows, macOS and Linux
------------------------------------
1. Open EventAssistant.AgentFramework.sln. Let Rider restore the packages.
2. Choose Run > Edit Configurations. Select M01.FirstAgent.Console.
   If it is missing, click +, choose .NET Project and select that project.
3. Open the Environment variables editor. Add one row for each name and
   value listed above. Enter the values without quotation marks.
4. Save the configuration. Select it in the toolbar and click Run.
   Choose the first example in the console menu.
5. For M01.FirstAgent.DevUI and later projects, repeat for each run
   configuration unless you use inherited settings as described in D.

Keep the configuration local. If Rider uses a launch profile, check
which profile is selected before editing it.

C. Visual Studio - Windows
--------------------------
1. Open EventAssistant.AgentFramework.sln. In Solution Explorer, right-click
   M01.FirstAgent.Console and choose Set as Startup Project.
2. Open the project's Properties > Debug > Open debug launch profiles UI.
3. Select the profile that runs the project. Under Environment variables,
   add the two names and values from step 4, without quotation marks.
4. Save, then press Ctrl+F5. Choose the first example in the console menu.
5. Repeat for each project profile, or use the Windows settings in D.

Visual Studio can save profile values in Properties/launchSettings.json.
Keep credentials out of this file. Check for personal settings before
sharing a project or committing changes.

D. Optional - reuse the settings across projects
-------------------------------------------------
Windows (PowerShell, Command Prompt, Rider and Visual Studio)
  Search Start for "Edit environment variables for your account".
  Under User variables, choose New for each of the two names in step 4.
  If a name already exists, check whether another project depends on it
  before editing it. Enter values without quotes. Confirm with OK.
  Completely exit and reopen your terminal and IDE. Remove any conflicting
  entries in the selected launch profile or run configuration.

macOS (zsh)
  Open ~/.zshrc in a text editor. Add the two export lines from A once,
  using your values. Save and open a new Terminal window.

Linux (Bash)
  Add the same two export lines to ~/.bashrc and open a new interactive
  Bash terminal. If you use zsh on Linux, use ~/.zshrc instead.

  On macOS and Linux, apps opened from the desktop may not inherit shell
  settings. For Rider, use B or fully quit Rider and start it from the
  configured terminal using the Rider command-line launcher if installed.

User and shell settings affect other projects too. To undo them, remove
the two entries you added and restart the terminal or IDE.

5. Verify the first agent
--------------------------
If you used Rider or Visual Studio, check the output of the first menu
example. The agent should suggest an agenda for 40 people in Antwerp.
You can skip the CLI commands below.

For the CLI, run this from the solution folder in the configured terminal:

  dotnet run --project src/M01.FirstAgent.Console -- minimal

The first run restores the packages and builds the project. The agent
then sends the supplied event brief to your deployment. If the console
prints an agenda for 40 people in Antwerp, your connection works. It can
differ from the recording.

To open the full demo menu, run:

  dotnet run --project src/M01.FirstAgent.Console

For the DevUI demo, reuse the same endpoint and deployment. Run the
following command and open http://127.0.0.1:5191/devui/ in your browser.

  dotnet run --project src/M01.FirstAgent.DevUI

Press Ctrl+C in the terminal to stop the local server.

If something goes wrong
-----------------------
Missing endpoint or deployment
  Check that you set both variables in the terminal or IDE profile
  that's actually starting the application.

Sign-in failed, 401 or 403
  Check your account, tenant and access in steps 2 and 3. The application
  uses DefaultAzureCredential, which can select a different signed-in
  identity before it tries the CLI. To use only your Azure CLI sign-in,
  set AZURE_TOKEN_CREDENTIALS to AzureCliCredential in the same IDE
  configuration as the two settings above, or use the matching terminal
  command below. Then restart the app. Make sure the Azure CLI is on
  the PATH available to the process launching the app.

  PowerShell:  $env:AZURE_TOKEN_CREDENTIALS = "AzureCliCredential"
  cmd.exe:     set "AZURE_TOKEN_CREDENTIALS=AzureCliCredential"
  Bash/zsh:    export AZURE_TOKEN_CREDENTIALS="AzureCliCredential"

  If access is still denied, check whether the resource requires a
  corporate network or VPN.

Deployment not found (404)
  Check that the deployment name and endpoint belong to the same resource
  and that the deployment has finished provisioning.

Rate limit exceeded (429)
  Wait before retrying. If this keeps happening, check the deployment's
  quota and capacity with your Azure administrator.

When you finish
---------------
If you created a deployment just for this course, keep it for the later
modules. Once you're done, review its costs and remove any dedicated
course resources you no longer need. Leave shared resources in place.

Running the later demos
-----------------------
Open EventAssistant.AgentFramework.sln and choose the project matching
the module number and demo. The web apps build on earlier modules, so
keep the src folder together. Run one web app at a time.

For Module 6 and the partner venue features in the Module 7 and 8 web
apps, open a second terminal in the solution folder and run:

  dotnet run --project src/PartnerVenueServer

Leave this terminal open while using the partner tools. The local MCP
endpoint is http://127.0.0.1:5188/mcp. The server uses sample venue data
and requires no Azure settings. Press Ctrl+C to stop it.

Further reading
---------------
https://learn.microsoft.com/azure/foundry/foundry-models/how-to/deploy-foundry-models
https://learn.microsoft.com/azure/foundry/foundry-models/how-to/configure-entra-id
https://learn.microsoft.com/cli/azure/authenticate-azure-cli-interactively
https://www.jetbrains.com/help/rider/Run_Debug_Configuration_dotNet_Project.html
https://learn.microsoft.com/visualstudio/debugger/project-settings-for-csharp-debug-configurations-dotnetcore
