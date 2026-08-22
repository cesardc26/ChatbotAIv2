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

            var servicioEvaluaCondiciones = sp.GetRequiredService<ServicioEvaluaCondiciones>();

            yield return AIFunctionFactory.Create(
                servicioEvaluaCondiciones.EvaluarCondiciones,
                new AIFunctionFactoryOptions
                {
                    Name = "evaluar_condiciones_clima",
                    Description = "Evalua una condición climatica (por ejemplo: 'soleado', 'lluvia ligera', 'nublado') y determina si es un buen momento para salir al aire libre."
                });

            //instancia del servicio
            var servicioObtenerCorreo = sp.GetRequiredService<ServicioObtenerCorreoFalso>();
            yield return AIFunctionFactory.Create(servicioObtenerCorreo.ObtenerCorreo);

            var servicioCorreos = sp.GetRequiredService<ServicioEnviarCorreoFalso>();
            var funcionEnviarCorreos = AIFunctionFactory.Create(servicioCorreos.EnviarCorreo);
            //funcion que requiere aprobación
            yield return new ApprovalRequiredAIFunction(funcionEnviarCorreos);
        }
    }
}
