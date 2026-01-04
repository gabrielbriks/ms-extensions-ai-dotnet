using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using OllamaSharp;

// Projeto de estudo / exemplo: demonstração simples do uso de Microsoft.Extensions.AI
// - Possui endpoints mínimos para testar chamadas de chat (Ollama local em Dev ou OpenAI em produção)
// - Ajuste a constante `openAiKey` antes de publicar (ou substitua por configuração/secret manager)
const string openAiKey = "CHAVE_AQUI";
var ollamaUrl = "http://localhost:11434";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Cache distribuído em memória (apenas para demonstração; em produção use Redis, etc.)
var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));

// Escolhe cliente conforme ambiente: Ollama local para desenvolvimento, OpenAI em produção
var client = app.Environment.IsDevelopment()
    ? new OllamaApiClient(ollamaUrl, "phi3:latest")
    : new OpenAI.Chat.ChatClient("gpt-4o-mini", openAiKey)
        .AsIChatClient();

// Um wrapper que adiciona cache ao cliente (exemplo de uso de ChatClientBuilder)
var cachedClient = new ChatClientBuilder(client)
    .UseDistributedCache(cache)
    .Build();

// Health-check / root
app.MapGet("/", async () =>
{
    return Results.Ok("API is running");
});

// Endpoint simples: envia apenas o prompt como texto
app.MapPost("/", async (Question question) =>
{
    var result = await client.GetResponseAsync(question.Prompt);
    return Results.Ok(result.Text);
});

// Endpoint com mensagens de chat (roles). Observe a criação de um array de ChatMessage.
app.MapPost("/v2", async (Question question) =>
{
    var result = await client.GetResponseAsync(new[]
    {
        new ChatMessage(ChatRole.System, "Você é um assistente útil que responde de forma clara e objetiva em até 50 palavras."),
        new ChatMessage(ChatRole.User, question.Prompt)
    });

    return Results.Ok(result.Text);
});

// Mesmo que /v2, mas usando o cliente com cache (exemplo teste)
app.MapPost("/v3", async (Question question) =>
{
    var result = await cachedClient.GetResponseAsync(new[]
    {
        new ChatMessage(ChatRole.System, "Você é um assistente útil que responde de forma clara e objetiva em até 50 palavras."),
        new ChatMessage(ChatRole.User, question.Prompt)
    });

    return Results.Ok(result.Text);
});

app.Run();

// Modelo usado pelo body das requisições POST: { "prompt": "..." }
public record Question(string Prompt);
