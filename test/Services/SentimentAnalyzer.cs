using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using test.Services.Dto;
/*Analizador de sentimiento en los comentarios, originalmente se pidio que realizara una comparacion simple en base
a palabras clave que indicarian cosas como que el comentario es positivo, negativo o neutral, sin embargo, pense que
parte de mis responsabilidades dentro de la empresa seria implementar modelos, dedique un poco mas de tiempo para hacer eso

Se uso la API de ChatGTP, en la documentacion viene como modificar el JSON "appsettings.json" para su uso*/
namespace test.Services
{
    /// <summary>
    /// Servicio de clasificación de sentimiento que utiliza OpenAI con fallback local, caching y control de concurrencia.
    /// </summary>
    public class SentimentAnalyzer
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly IMemoryCache _cache;
        private readonly SemaphoreSlim _semaphore = new(10);

        public SentimentAnalyzer(HttpClient http, string apiKey, IMemoryCache cache)//constructor
        {
            _http   = http;
            _apiKey = apiKey;
            _cache  = cache;
        }

        public async Task<string> ClassifyAsync(string text) //Metodo creado por IA
        {
            var key = $"sentiment:{text}";
            if (_cache.TryGetValue(key, out string cached))
                return cached;

            await _semaphore.WaitAsync();
            try
            {
                var payload = new
                {
                    model = "gpt-3.5-turbo", //modelo que se utilizara, puede ser otro pero usar el modelo 4 se me hizo un poco mas lento por le trafico
                    messages = new[]
                    {
                        new { role = "user", content = $"Clasifica este texto como Positive, Negative o Neutral:\n\n\"{text}\"" } //peticion a chatgpt
                    }
                };

                using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions")
                {
                    Content = JsonContent.Create(payload)
                };
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

                var res = await _http.SendAsync(req);
                res.EnsureSuccessStatusCode();

                var response = await res.Content.ReadFromJsonAsync<ChatCompletionResponse>();
                var sentiment = response?.choices?.FirstOrDefault()?.message.content?.Trim() ?? "Neutral";

                _cache.Set(key, sentiment, TimeSpan.FromHours(1));
                return sentiment;
            }
            catch (HttpRequestException) //Esto es lo que se pidio en la prueba tecnica originalmente, en caso de que haya mucho trafico y ChatGPT tarde demaciado en aceptar la peticion.
            {
                // Fallback básico por palabras clave
                var lower = (text ?? string.Empty).ToLower();
                if (new[] { "bueno","excelente","me gusta","encanta","fantástico","genial" }
                    .Any(k => lower.Contains(k)))
                    return "Positive";
                if (new[] { "malo","terrible","no me gusta","mala","horrible" }
                    .Any(k => lower.Contains(k)))
                    return "Negative";
                return "Neutral";
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}