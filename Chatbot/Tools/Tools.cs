using Chatbot.Servicios;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chatbot.Tools
{
    internal static class Tools
    {
        internal static IEnumerable<AITool> ObtenerTools(this IServiceProvider sp)
        {
            var servicioClima = sp.GetRequiredService<IServicioClima>();

            yield return AIFunctionFactory.Create(
                servicioClima.ObtenerClima,
                new AIFunctionFactoryOptions
                {
                    Name = "obtener_clima",
                    Description = "Obtiene el clima actual de la ciudad indicada"
                });
        }
    }
}
