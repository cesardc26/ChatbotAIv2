using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Chatbot.Servicios
{
    internal class ServicioObtenerCorreoFalso
    {
        [Description("Obtiene el correo de una persona")]
        public string ObtenerCorreo([Description("Obtiene el correo de una persona")] string nombre) => $"{nombre}@ejemplo.com";
    }
}
