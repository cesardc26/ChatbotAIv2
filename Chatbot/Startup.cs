using Anthropic;
using Chatbot.Servicios;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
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

            //agregamos el servicio del clima
            //esta linea practicamente se agrega el servicio del clima falso, el cual es un servicio con ciudades y climas ya definidos o quemados
            //builder.Services.AddTransient<IServicioClima, ServicioClimaFalso>();

            //en este añadimos un servicio el cual consumimos una api donde consulta el clima de cualquier ciudad
            builder.Services.AddTransient<IServicioClima, ServiciosClimaOpenWeather>();
            builder.Services.AddTransient<ServicioEvaluaCondiciones>();
            //filtrar los mensajes que retorna la consola, asi que se filtra
            builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.None);
            builder.Services.AddHttpClient();

            builder.Services.AddTransient<ServicioEnviarCorreoFalso>();
            builder.Services.AddTransient<ServicioObtenerCorreoFalso>();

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
                    //la temperatura baja genera respuestas mas predecibles y una alta, tiene mas variabilidad (procesos mas creativos) depende del tipo de aplicacion
                    o.Temperature = 0.7f;

                    o.Tools = [.. Tools.Tools.ObtenerTools(sp)];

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
                .UseFunctionInvocation(null, c =>
                {
                    //la ia puede ver los errores de tools
                    c.IncludeDetailedErrors = true;
                })
                        .Use(async (messages, options, next, cancellationToken) =>
                        {
                            await next(messages, options, cancellationToken);
                        })
                .Build(sp);
            });
        }
    }
}
