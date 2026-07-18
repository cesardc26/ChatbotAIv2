using Anthropic;
using Anthropic.Models.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Chatbot.Chatbots
{
    internal class ChatbotAnthropic
    {
        //son sdk distintos, pero hace lo mismo que OPENAI
        internal static async Task Correr()
        {
            string llave = Environment.GetEnvironmentVariable("CLAUDE_LLAVE")!;
            var cliente = new AnthropicClient
            {
                ApiKey = llave
            };

            var modelo = "claude-haiku-4-5";

            Console.WriteLine("IA: Hola, Puedes escribir tus preguntas o presionar Enter para Salir");
            Console.WriteLine();

            var mensajes = new List<MessageParam>();

            var systemPromptCsharp = """
                Eres un asistente que es experto en C# y .NET.
                Debes responder en español y dando ejemplos.
                Las respuestas deben ser en texto plano, no usar formatos como markdown.
                """;

            while (true)
            {
                var sb = new StringBuilder();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Tú: ");
                var entrada = Console.ReadLine();
                Console.ResetColor();

                if (string.IsNullOrEmpty(entrada))
                {
                    break;
                }

                mensajes.Add(new MessageParam
                {
                    Role = Role.User,
                    Content = entrada
                });

                Console.WriteLine();
                Console.Write($"IA: ");

                var parametros = new MessageCreateParams
                {
                    //tope de tokens
                    MaxTokens = 1024,
                    Model = modelo,
                    System = systemPromptCsharp,
                    Messages = mensajes
                };

                await foreach (var actualizacion in cliente.Messages.CreateStreaming(parametros))
                {
                    var texto = ExtraerTextoDelta(actualizacion);

                    if (!string.IsNullOrEmpty(texto))
                    {
                        sb.Append(texto);
                        Console.Write(texto);
                    }

                }

                mensajes.Add(new MessageParam
                {
                    Role = Role.Assistant,
                    Content = sb.ToString()
                });

                Console.WriteLine();
                Console.WriteLine();
            }
                
        }

        //metodo para parsear el contenido que viene de claude
        private static string? ExtraerTextoDelta(object? actualizacion)
        {
            var json = actualizacion?.ToString();
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if(!root.TryGetProperty("type", out var typeProp) || typeProp.GetString() != "content_block_delta")
                {
                    return null;
                }
                if (!root.TryGetProperty("delta", out var deltaProp))
                {
                    return null;
                }
                if (!deltaProp.TryGetProperty("type", out var deltaTypeProp) || deltaTypeProp.GetString() != "text_delta")
                {
                    return null;
                }
                if (!deltaProp.TryGetProperty("text", out var textProp))
                {
                    return null;
                }

                return textProp.GetString();

            }
            catch (JsonException)
            {
                return null;
            }

        }
    }

}
