using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Xunit;
using test.Services;
using test.Services.Dto;
//Testeo del analizador de sentimientos en comentarios, creado por IA
namespace test.Tests
{
    public class SentimentAnalyzerTests
    {
        // Helper para crear HttpClient con respuesta simulada
        private HttpClient CreateHttpClient(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handlerFunc)
        {
            var handler = new DelegatingHandlerStub(handlerFunc);
            return new HttpClient(handler) { BaseAddress = new Uri("https://api.openai.com/") };
        }

        [Fact]
        public async Task ClassifyAsync_ReturnsModelResult_WhenApiSucceeds()
        {
            var apiResponse = new ChatCompletionResponse
            {
                choices = new[]
                {
                    new Choice { message = new Message { content = "Neutral" } }
                }
            };
            var client = CreateHttpClient((req, ct) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(apiResponse)
                }));
            var cache = new MemoryCache(new MemoryCacheOptions());
            var analyzer = new SentimentAnalyzer(client, "dummy-key", cache);

            var result = await analyzer.ClassifyAsync("Cualquier texto");
            Assert.Equal("Neutral", result);
        }

        [Theory]
        [InlineData("Me encanta la prueba", "Positive")]
        [InlineData("Esto es muy malo", "Negative")]
        [InlineData("Texto inconcluso", "Neutral")]
        public async Task ClassifyAsync_Fallback_KeywordBased(string input, string expected)
        {
            // Simular fallo HTTP
            var client = CreateHttpClient((req, ct) => throw new HttpRequestException());
            var cache = new MemoryCache(new MemoryCacheOptions());
            var analyzer = new SentimentAnalyzer(client, "dummy-key", cache);

            var result = await analyzer.ClassifyAsync(input);
            Assert.Equal(expected, result);
        }

        // Stub handler
        private class DelegatingHandlerStub : DelegatingHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;
            public DelegatingHandlerStub(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
            {
                _handler = handler;
            }
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => _handler(request, cancellationToken);
        }
    }
}
