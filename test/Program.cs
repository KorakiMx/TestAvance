using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using test.Data;
using Polly;
using Polly.Extensions.Http;
using System.Net;
using Microsoft.Extensions.Caching.Memory;
using test.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

//Servicios para el constructor de la base de datos SQL
builder.Services.AddDbContext<ApplicationDbContext>(Options =>
    Options.UseSqlServer(
        builder.Configuration.GetConnectionString("Defaultconnection")
    ));


//Registrar cache en memoria, esto se hizo por si hay mucho trafico en GPT entonces comparar si los comentarios anteriores son similares
//usar el analisis anteriormente realizado y asi no tener que usar GPT
builder.Services.AddMemoryCache();

//HttpClient con retry y circuit breaker, por si tarda en responder GPT esto vuelve a intentarlo varias veces, servicio generado por IA
builder.Services.AddHttpClient<SentimentAnalyzer>()
    .AddPolicyHandler(HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(
            5,
            retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
        ))
    .AddPolicyHandler(HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 3,
            durationOfBreak: TimeSpan.FromSeconds(30)
        ));

//Registrar SentimentAnalyzer (inyecta HttpClient e IMemoryCache)
builder.Services.AddSingleton<SentimentAnalyzer>(sp =>
    new SentimentAnalyzer(
        sp.GetRequiredService<HttpClient>(),
        builder.Configuration["OpenAI:ApiKey"]!,
        sp.GetRequiredService<IMemoryCache>()
    )
);

var app = builder.Build();

// **Auto-migraciones**: crea la BD y aplica las migraciones pendientes
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

app.MapControllers();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/", () => Results.Redirect("/api/comments"));

app.Run();

public partial class Program { } //Solo se hace publico para poder realizar las pruebas de .NET 
