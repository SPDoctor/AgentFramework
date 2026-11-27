using System;
using System.ComponentModel;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Plugins;

var deploymentName = "gpt-5";
var endpoint = Environment.GetEnvironmentVariable("endpoint_" + deploymentName, EnvironmentVariableTarget.User) ?? throw new InvalidOperationException("Azure endpoint is not set.");
var credential = new AzureCliCredential();

// Create the model hosting client
var client = new AIProjectClient(new Uri(endpoint), credential);

[Description("Get the weather for a given location.")]
static string GetWeather([Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is clear blue skies with a high of 10°C.";

// Create the weather agent
var weatherAgent = client.AsAIAgent(
    model: deploymentName,
    instructions: "You are a helpful agent giving weather information.",
    tools: [AIFunctionFactory.Create(GetWeather)]
  );

// Create the chat client
var agent = client.AsAIAgent(
    model: deploymentName,
    instructions: "You are a helpful assistant who responds to the user in the style of William Shakespeare.",
    tools: [
      weatherAgent.AsAIFunction(),
      AIFunctionFactory.Create(LightPlugin.LightOn),
      AIFunctionFactory.Create(LightPlugin.LightOff),
      AIFunctionFactory.Create(LightPlugin.LightFlash),
      AIFunctionFactory.Create(TimePlugin.Time)
    ]
  );

AgentSession session = await agent.CreateSessionAsync();
Console.Write("agent listening (" + deploymentName + ")> ");
var prompt = Console.ReadLine();
while(prompt != "quit")
{
    var response = await agent.RunAsync(prompt, session);
    Console.WriteLine(response.Text);
    Console.Write("agent listening > ");
    prompt = Console.ReadLine();
}























// Streaming agent interaction with function tools.
// await foreach (var update in weatherAgent.CompleteStreamingAsync("What is the weather like in Amsterdam?"), chatOptions)
// {
//     Console.WriteLine(update);
// }
