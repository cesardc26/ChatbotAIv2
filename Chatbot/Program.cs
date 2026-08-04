using Chatbot;
using Chatbot.Chatbots;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text;

Utilidades.CargarVariablesDeAmbiente();

////await ChatbotOpenAI.Correr();
//////await ChatbotAnthropic.Correr();
///TODO ESTO SE COMENTA YA QUE SE CREO UNA CLASE STARTUP DONDE ESTÁ ESTA LOGICA
//var modeloOpenAI = "gpt-5.4-nano";
//var llaveOpenAI = Environment.GetEnvironmentVariable("OPENAI_LLAVE");
//var clienteOpenAI = new OpenAI.Chat.ChatClient(modeloOpenAI, llaveOpenAI).AsIChatClient();

////omitimos todo el codigo de parse que se realiza en la clase chatbotAnthropic
//var modeloAnt = "claude-haiku-4-5";
//string llaveAnt = Environment.GetEnvironmentVariable("CLAUDE_LLAVE")!;
//IChatClient clienteAnt = new AnthropicClient()
//{
//    ApiKey = llaveAnt
//}.AsIChatClient()
//.AsBuilder()
//.ConfigureOptions(c => c.ModelId = modeloAnt)
//.Build();

//todo esto hace que el codigo sea mas simple y mas flexible 

//se ajusta que el proveedor y modelo sea asignado de forma dinamica
//var proveedor = "openai";
//var modelo = "gpt-5.4-nano";

//Ejemplo: dotnet run -- openai gpt-5.4-nano
//Ejemplo: dotnet run -- claude claude-haiku-4-5

//puedo seleccionar desde la consola, que proveedor y que modelo

var proveedor = args.Length >0 ? args[0].ToLowerInvariant() : "openai"; //primer valor que se digita en consola o si no openai
var modeloPorDefecto = proveedor == "openai" ? "gpt-5.4-nano" : "claude-haiku-4-5";
var modelo = args.Length > 1 ? args[1] : modeloPorDefecto;

Console.WriteLine($"{proveedor}: {modelo}");

var builder = Host.CreateApplicationBuilder(args); 
Startup.ConfigureServices(builder, proveedor, modelo);
var host = builder.Build();

var chatClient = host.Services.GetRequiredService<IChatClient>();

await ChatBot.Correr(chatClient);