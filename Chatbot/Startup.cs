using Anthropic;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chatbot
{
    internal class Startup
    {
        public static void ConfigureServices (HostApplicationBuilder builder, string proveedor, string ? modelo)
        {
            string llaveOpenAI = Environment.GetEnvironmentVariable("OPENAI_LLAVE")!;
            string llaveAnthropicAI = Environment.GetEnvironmentVariable("CLAUDE_LLAVE")!;

            builder.Services.AddSingleton<IChatClient>(sp =>
            {
                var cliente = proveedor switch
                {
                    "openai" => new OpenAI.Chat.ChatClient(modelo ?? "gpt-5.4-nano", llaveOpenAI).AsIChatClient(),
                    "claude" => new AnthropicClient()
                    {
                        ApiKey = llaveAnthropicAI,
                    }.AsIChatClient().AsBuilder().ConfigureOptions(c => c.ModelId = modelo ?? "claude-haiku-4-5").Build(),
                      _ => throw new ArgumentException($"Proveedor desconocido : { proveedor }")

                };
                return cliente.AsBuilder()
                .ConfigureOptions(o =>
                {
                    o.MaxOutputTokens = 1000;
                    //la temperatura baja genera respuestas mas predecibles y una alta, tiene mas variabilidad (procesos mas creativos)
                    o.Temperature = 0.7f;
                })
                //.Use(async (mensajes, opciones, next, cancellationToken) =>
                //{
                //    Console.WriteLine();
                //    Console.ForegroundColor = ConsoleColor.Green;
                //    Console.WriteLine("Antes de llamar al modelo....");
                //    Console.ResetColor();

                //    await next(mensajes, opciones, cancellationToken); //Middleware

                //    Console.WriteLine();
                //    Console.ForegroundColor = ConsoleColor.Green;
                //    Console.WriteLine("Despues de llamar al modelo....");
                //    Console.ResetColor();
                //})
                .Build(sp);
            });
        }
    }
}
