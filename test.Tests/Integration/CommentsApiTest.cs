// Archivo: test.Tests/Integration/CommentsApiTests.cs

using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using test;
using test.Models;
using Xunit;

namespace test.Tests.Integration
{
    public class CommentsApiTests :
        IClassFixture<WebApplicationFactory<Program>>  // Program es tu entry-point
    {
        private readonly HttpClient _client;

        public CommentsApiTests(WebApplicationFactory<Program> factory)
        {
            // levanta la API con tu configuración real (override de DB en memoria si quieres)
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task PostAndGetComments_FullFlow_Works()
        {
            // 1) POST
            var dto = new { productId = 99, userId = 7, commentText = "Integración OK" };
            var postResponse = await _client.PostAsJsonAsync("/api/comments", dto);

            postResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            var created = await postResponse.Content.ReadFromJsonAsync<Comment>();
            created.Should().NotBeNull();
            created!.ProductId.Should().Be(99);
            created.UserId.Should().Be(7);
            created.CommentText.Should().Be("Integración OK");
            // el sentimiento debe ser alguno de los tres
            new[] { "Positive", "Negative", "Neutral" }
                .Should().Contain(created.Sentiment);

            // 2) GET all
            var getResponse = await _client.GetAsync("/api/comments");
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var list = await getResponse.Content.ReadFromJsonAsync<Comment[]>();
            list.Should().NotBeNull();
            list.Should().ContainSingle(c => c.Id == created.Id);
        }
    }
}
