using Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace Chatbot.Servicios
{
    internal class ServiciosClimaOpenWeather(HttpClient httpClient) : IServicioClima
    {
        public async Task<string> ObtenerClima(string ciudad)
        {
            var apikey = Environment.GetEnvironmentVariable("CLIMA_API_KEY");
            var ciudadURL = Uri.EscapeDataString(ciudad);
            var url = $"http://api.weatherapi.com/v1/current.json?key={apikey}&q={ciudadURL}&aqi=no&lang=es";
            var weatherResponse = await httpClient.GetFromJsonAsync<WeatherResponse>(url);
            return weatherResponse!.Current.Condition.Text; //texto que describe el clima
        }

        //deserealiza la data que viene
        public class WeatherResponse
        {
            [JsonPropertyName("current")]
            public Current Current { get; set; } = default!;
        }
        public class Current
        {
            [JsonPropertyName("condition")]
            public Condition Condition { get; set; } = default!;
        }
        public class Condition
        {
            [JsonPropertyName("text")]
            public string Text { get; set; } = default!;
        }
    }
}
