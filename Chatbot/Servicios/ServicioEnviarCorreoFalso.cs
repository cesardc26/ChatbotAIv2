using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Chatbot.Servicios
{
    internal class ServicioEnviarCorreoFalso
    {
        [Description("Obtiene el correo de una persona")]
        public Task EnviarCorreo(
            [Description("Cuerpo del correo")] string cuerpo,
            [Description("Asunto del correo")] string asunto,
            [Description("Correo del Destinatario")] string destinatario)
        {
            Console.WriteLine("Enviando el correo...");

            Console.WriteLine($"""
                Destinatario: {destinatario}
                Asunto: {asunto}

                Cuerpo:
                {cuerpo}

                """);
            Console.WriteLine("Correo enviado...");

            return Task.CompletedTask;
        }
    }
}
