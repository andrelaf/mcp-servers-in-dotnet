using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Client;
using OpenAI;

var config = new ConfigurationBuilder()
	.SetBasePath(Directory.GetCurrentDirectory())
	.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
	.Build();

var apiKey = config["OpenAI:ApiKey"];
var modelName = config["OpenAI:ModelName"];
var chatClient = new ChatClientBuilder(new OpenAIClient(apiKey).GetChatClient(modelName).AsIChatClient())
	.UseFunctionInvocation()
	.Build();

var localMcpServer = await McpClient.CreateAsync(new StdioClientTransport(new()
{
	Command = "dotnet",
	Arguments = ["run", "--project", config["StdioCoordinateServer:ProjectPath"]],
	Name = "stdio-coordinate-server"
}));

var remoteMcpServer = await McpClient.CreateAsync(new HttpClientTransport(new()
{
	Endpoint = new Uri(config["StreamableHttpGeocodingServer:BaseUrl"]),
	Name = "streamable-http-geocoding-server"
}));

List<AITool> availableTools = [.. await localMcpServer.ListToolsAsync(), .. await remoteMcpServer.ListToolsAsync()];

var messages = new List<ChatMessage>();
while (true)
{
	Console.Write("User: ");
	messages.Add(new ChatMessage(ChatRole.User, Console.ReadLine()));

	Console.Write("\nAI: ");
	List<ChatResponseUpdate> updates = [];
	await foreach (var update in chatClient.GetStreamingResponseAsync(messages, new() { Tools = availableTools }))
	{
		Console.Write(update);
		updates.Add(update);
	}
	Console.WriteLine("\n");

	messages.AddMessages(updates);
}