
// ﻿using Anthropic.SDK;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Client;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

// Semantic Kernel
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;


var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddEnvironmentVariables()
    .AddUserSecrets<Program>();

// Ensure only the desired appsettings are loaded per environment
// In Development: only appsettings.Development.json
// Otherwise: only appsettings.json
builder.Configuration.Sources.Clear();
// if (builder.Environment.IsDevelopment())
// {
//     builder.Configuration.AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true);
// }
// else
// {
    builder.Configuration.AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true);
// }

var chatCompletionConfig = builder.Configuration.GetSection("AzureOpenAIChatCompletion");

IClientTransport clientTransport;
var (command, arguments) = GetCommandAndArguments(args);

if (command == "http")
{
    // make sure AspNetCoreMcpServer is running
    clientTransport = new SseClientTransport(new()
    {
        Endpoint = new Uri("http://localhost:3001")
    });
}
else
{
    clientTransport = new StdioClientTransport(new()
    {
        Name = "Demo Server",
        Command = command,
        Arguments = arguments,
    });
}
await using var mcpClient = await McpClientFactory.CreateAsync(clientTransport!);

var tools = await mcpClient.ListToolsAsync();
foreach (var tool in tools)
{
    Console.WriteLine($"Connected to server with tools: {tool.Name}");
}

var endpoint = chatCompletionConfig["Endpoint"] ??
                    throw new InvalidOperationException("Please set the AZURE_OPENAI_ENDPOINT environment variable.");
var apiKey = chatCompletionConfig["ApiKey"] ??
                    throw new InvalidOperationException("Please set the AZURE_OPENAI_API_KEY environment variable.");

var kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion(
        deploymentName: "gpt-4o",
        endpoint: endpoint,
        apiKey: apiKey
    )
    .AddAzureOpenAIChatClient(
        deploymentName: "gpt-4o",
        endpoint: endpoint,
        apiKey: apiKey
    )
    .Build();

var chatClient = kernel.GetRequiredService<IChatClient>();

// using var anthropicClient = new AnthropicClient(new APIAuthentication(builder.Configuration["ANTHROPIC_API_KEY"]))
//     .Messages
//     .AsBuilder()
//     .UseFunctionInvocation()
//     .Build();

var options = new ChatOptions
{
    MaxOutputTokens = 1000,
    ModelId = "gpt-4o",
    Tools = [.. tools]
};

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("MCP Client Started!");
Console.ResetColor();

var messages = new List<ChatMessage>();
// Give initial instructions
var systemMessage = new ChatMessage(ChatRole.System, """
You are a helpful assistant. Answer the user's questions to the best of your ability.
You are supporting the user in their tasks of creating cost estimation for different Azure services.
It is important to keep the SKU ID always tight to the product name as this will be required to query the price.
""");
messages.Add(systemMessage);

var sb = new StringBuilder();

PromptForInput();
while(Console.ReadLine() is string query && !"exit".Equals(query, StringComparison.OrdinalIgnoreCase))
{
    if (string.IsNullOrWhiteSpace(query))
    {
        PromptForInput();
        continue;
    }

    messages.Add(new ChatMessage(ChatRole.User, query));

    // await foreach (var message in anthropicClient.GetStreamingResponseAsync(messages, options))
    // {
    //     Console.Write(message);
    //     sb.Append(message.ToString());
    // }


    await foreach (var message in chatClient.GetStreamingResponseAsync(messages, options))
    {
        Console.Write(message);
        sb.Append(message.ToString());
    }

    Console.WriteLine();
    sb.AppendLine();
    messages.Add(new ChatMessage(ChatRole.Assistant, sb.ToString()));
    sb.Clear();

    PromptForInput();
}

static void PromptForInput()
{
    Console.WriteLine("Enter a command (or 'exit' to quit):");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("> ");
    Console.ResetColor();
}

/// <summary>
/// Determines the command (executable) to run and the script/path to pass to it. This allows different
/// languages/runtime environments to be used as the MCP server.
/// </summary>
/// <remarks>
/// This method uses the file extension of the first argument to determine the command, if it's py, it'll run python,
/// if it's js, it'll run node, if it's a directory or a csproj file, it'll run dotnet.
///
/// If no arguments are provided, it defaults to running the QuickstartWeatherServer project from the current repo.
///
/// This method would only be required if you're creating a generic client, such as we use for the quickstart.
/// </remarks>
static (string command, string[] arguments) GetCommandAndArguments(string[] args)
{
    return args switch
    {
        [var mode] when mode.Equals("http", StringComparison.OrdinalIgnoreCase) => ("http", args),
        [var script] when script.EndsWith(".py") => ("python", args),
        [var script] when script.EndsWith(".js") => ("node", args),
        [var script] when Directory.Exists(script) || (File.Exists(script) && script.EndsWith(".csproj")) => ("dotnet", ["run", "--project", script]),
        _ => ("dotnet", ["run", "--project", Path.Combine(GetCurrentSourceDirectory(), "../CostMCPConsole")])
    };
}

static string GetCurrentSourceDirectory([CallerFilePath] string? currentFile = null)
{
    Debug.Assert(!string.IsNullOrWhiteSpace(currentFile));
    return Path.GetDirectoryName(currentFile) ?? throw new InvalidOperationException("Unable to determine source directory.");
}