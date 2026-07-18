using Anthropic;
using Chatbot;
using Chatbot.Chatbots;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using System.Text;

Utilidades.CargarVariablesDeAmbiente();

//await ChatbotOpenAI.Correr();
////await ChatbotAnthropic.Correr();
var modeloOpenAI = "gpt-5.4-nano";
var llaveOpenAI = Environment.GetEnvironmentVariable("OPENAI_LLAVE");
var clienteOpenAI = new OpenAI.Chat.ChatClient(modeloOpenAI, llaveOpenAI).AsIChatClient();

//omitimos todo el codigo de parse que se realiza en la clase chatbotAnthropic
var modeloAnt = "claude-haiku-4-5";
string llaveAnt = Environment.GetEnvironmentVariable("CLAUDE_LLAVE")!;
IChatClient clienteAnt = new AnthropicClient()
{
    ApiKey = llaveAnt
}.AsIChatClient()
.AsBuilder()
.ConfigureOptions(c => c.ModelId = modeloAnt)
.Build();

//todo esto hace que el codigo sea mas simple y mas flexible 

await ChatBot.Correr(clienteAnt);