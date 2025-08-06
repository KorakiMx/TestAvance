# Prueba Técnica BackEnd

Esta es una API RESTful en C# (.NET 9.0) que recibe comentarios, clasifica su sentimiento usando OpenAI GPT-3.5 con fallback local, y los almacena en SQL Server.

## Tecnologías

* .NET 9.0 (ASP.NET Core Web API)
* Entity Framework Core 9.0 (SQL Server)
* Docker & Docker Compose
* OpenAI GPT-3.5 (clasificación de sentimiento)
* Polly (retry, circuit-breaker)
* xUnit & FluentAssertions (pruebas unitarias e integración)

## Requisitos

* [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
* [Docker & Docker Compose](https://www.docker.com/get-started)
* Clave de OpenAI (variable de entorno `OPENAI_API_KEY` o en `appsettings.json` bajo `OpenAI:ApiKey`)

## Clonar y ejecutar localmente

1. Clona este repositorio:

   ```bash
   git clone <url> prueba-backend
   cd prueba-backend/test
   ```
2. Configura tu `appsettings.json` o variable de entorno:

   ```json
   {
     "OpenAI": { "ApiKey": "sk-..." },
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MiApiDb;Trusted_Connection=True;"
     }
   }
   ```
3. Ejecuta migraciones y arranca:

   ```bash
   dotnet ef database update
   dotnet run
   ```
4. Prueba endpoints con `curl`:

   ```bash
   # POST
   curl -X POST http://localhost:5138/api/comments \
        -H "Content-Type: application/json" \
        -d '{"productId":1,"userId":42,"commentText":"Me encanta este producto"}'

   # GET all
   curl http://localhost:5138/api/comments

   # GET filtered
   curl http://localhost:5138/api/comments?sentiment=Positive&productId=1

   # GET summary
   curl http://localhost:5138/api/comments/sentiment-summary
   ```

## Docker & Docker Compose

En la raíz (`test/`):

```bash
# Levanta SQL Server y la API
docker-compose up -d --build

# Comprueba servicio
curl http://localhost:5138/api/comments
```

## Esquema de la base de datos

```sql
CREATE TABLE Comments (
    Id INT IDENTITY PRIMARY KEY,
    ProductId INT NOT NULL,
    UserId INT NOT NULL,
    CommentText NVARCHAR(MAX) NOT NULL,
    Sentiment NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
);
```

## Pruebas automatizadas

* **Unitarias**: lógica de `SentimentAnalyzer` (OpenAI y fallback).
* **Integración**: flujo completo POST→GET con `WebApplicationFactory<Program>`.

```bash
cd test.Tests
dotnet test
```

## Suposiciones y decisiones de diseño

* Se usa GPT-3.5 para clasificación de sentimiento y fallback local por palabras clave.
* Se aplican políticas de resiliencia con Polly (retry, circuit-breaker).
* Se incluye caching en memoria y limitación de concurrencia.
* Docker Compose orquesta la API y SQL Server.

---

Desarrollado por Joshua.
