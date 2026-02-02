// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
	.AddMcpServer()
	.WithStdioServerTransport()
	 .WithToolsFromAssembly()
		 .WithResourcesFromAssembly()
		 .WithPromptsFromAssembly();

await builder.Build().RunAsync();