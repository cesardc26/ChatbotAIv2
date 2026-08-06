using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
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
            var systemPromptGeneral = """
                Eres un asistente que responde preguntas generales.
                Debes responder en español.
                Las respuestas deben ser en texto plano, no usar formatos como markdown.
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
                var sb = new StringBuilder();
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
                await foreach (var fragmento in cliente.GetStreamingResponseAsync(mensajes))
                {
                    sb.Append(fragmento);
                    Console.Write(fragmento);
                }

                mensajes.Add(new ChatMessage(role: ChatRole.Assistant, sb.ToString()));

                Console.WriteLine();
                Console.WriteLine();
            }
        }
    }
}
