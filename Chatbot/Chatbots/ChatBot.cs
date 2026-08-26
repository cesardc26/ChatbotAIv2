using Chatbot.Servicios;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;

namespace Chatbot.Chatbots
{
    internal class ChatBot
    {
        //con ICHATCLIENT puedo usar otro modelo (que soporte claro) y ajustarlo desde aca, sin necesidad de crear una clase por cada modelo como se venia haciendo
        internal static async Task Correr(IChatClient cliente)
        {

            Console.WriteLine("IA: Hola, Puedes escribir tus preguntas o presionar Enter para Salir");
            Console.WriteLine();

            //historial de mensajes
            var mensajes = new List<ChatMessage>();

            //el system prompt puede cambiar el comportamiento del modelo/chatbot que viene por defecto
            //se ajusta para el tema de validaciones del asunto en el envio de correo falso
            var systemPromptGeneral = """
                Eres un asistente que responde preguntas generales.
                Debes responder en español.
                Las respuestas deben ser en texto plano, no usar formatos como markdown.

                Si un tool falla, lee el mensaje de la excepción para ver si puedes arreglarlo haciendo algún ajuste. Comunícale al usuario cualquier ajuste que vayas a realizar.
                """;
            var systemPromptCsharp = """
                Eres un asistente que es experto en C# y .NET.
                Debes responder en español y dando ejemplos.
                Las respuestas deben ser en texto plano, no usar formatos como markdown.
                """;
            var systemPromptPython = """
                Eres un asistente que es experto en Python.
                Debes responder en español y dando ejemplos.
                Las respuestas deben ser en texto plano, no usar formatos como markdown.
                """;

            mensajes.Add(new ChatMessage(role: ChatRole.System, systemPromptGeneral));

            while (true)
            {
                //con el stringbuilder podemos construir un string parte por parte
                //var sb = new StringBuilder();
                //nuestras peticiones estaran en azul
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Tú: ");
                var entrada = Console.ReadLine();
                Console.ResetColor();

                //si el mensaje es vacio salimos
                if (string.IsNullOrEmpty(entrada))
                {
                    break;
                }

                //se agrega las solicitudes y mensajes a la lista
                mensajes.Add(new ChatMessage(role: ChatRole.User, entrada));

                Console.WriteLine();

                ////luego la IA responde basado con el historial de mensajes para tener el contexto, mensajes del usuario y del modelo
                //var respuesta = await cliente.CompleteChatAsync(mensajes);

                //var respuestaIA = respuesta.Value.Content[0].Text;

                ////rol de asistente le mandamos el historial de mensajes
                //mensajes.Add(new AssistantChatMessage(respuestaIA));

                Console.Write($"IA: ");

                //esto es para que la respuesta vaya apareciendo a medida que la ia vaya escribiendo (mejor experiencia de usuario) NO ES MAS RAPIDO
                //la libreria de Ichatcliente se encarga de todo lo relacionado al streaming y retorno de texto de la api

                while(true)
                {
                    var update = new List<ChatResponseUpdate>();
                    await foreach (var responseUpdate in cliente.GetStreamingResponseAsync(mensajes))
                    {
                        update.Add(responseUpdate);

                        foreach (var contenido in responseUpdate.Contents)
                        {
                            if(contenido is TextContent contenidoTexto)
                            {
                                Console.Write(contenidoTexto);
                            }
                        }
                        //comentamos ya que en el update tendremos el contenido completo
                        //sb.Append(responseUpdate);
                        
                    }
                    var respuesta = update.ToChatResponse();
                    mensajes.AddMessages(respuesta);

                    //revisar si esa respuesta tiene una funcion de aprobación
                    var solicitudAprobacion = respuesta.Messages
                                              .SelectMany(m => m.Contents)
                                              .OfType<ToolApprovalRequestContent>()
                                              .FirstOrDefault();

                    if(solicitudAprobacion is not null)
                    {
                        Console.WriteLine();
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("La IA desea ejecutar una acción sensible.");

                        //informarle al usuario lo que se quiere hacer
                        if(solicitudAprobacion.ToolCall is FunctionCallContent functionCall)
                        {
                            Console.WriteLine($"Tool: {ConvertirNombreDeFuncion(functionCall.Name)}");

                            if(functionCall.Arguments is not null)
                            {
                                foreach(var argumento in functionCall.Arguments)
                                {
                                    Console.WriteLine($"{argumento.Key}: {argumento.Value}");
                                }
                            }
                        }

                        Console.ResetColor();
                        Console.WriteLine("¿Deseas aprobar esta acción? (s/n): ");
                        var aprobada = Console.ReadLine().Trim().ToLower() == "s";
                        var respuestaAprobacion = solicitudAprobacion.CreateResponse(aprobada);

                        mensajes.Add(new ChatMessage(ChatRole.User, [respuestaAprobacion]));
                        Console.WriteLine();
                        Console.WriteLine("IA: ");
                        continue;
                    }

                    Console.WriteLine();
                    Console.WriteLine();
                    break;
                }

            }
        }
                

                private static string ConvertirNombreDeFuncion(string nombre)
                {
                    return nombre switch
                    {
                        "EnviarCorreo" => "Enviar Correo",
                        _ => nombre
                    };
                }
        }
    }

