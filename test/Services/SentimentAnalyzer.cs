using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using test.Services.Dto;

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

        public SentimentAnalyzer(HttpClient http, string apiKey, IMemoryCache cache)
        {
            _http   = http;
            _apiKey = apiKey;
            _cache  = cache;
        }

        public async Task<string> ClassifyAsync(string text)
        {
            var key = $"sentiment:{text}";
            if (_cache.TryGetValue(key, out string cached))
                return cached;

            await _semaphore.WaitAsync();
            try
            {
                var payload = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "user", content = $"Clasifica este texto como Positive, Negative o Neutral:\n\n\"{text}\"" }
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
            catch (HttpRequestException)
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