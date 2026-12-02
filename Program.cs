using RAGKnowledgeAssistant.Application.Abstractions;
using RAGKnowledgeAssistant.Application.Services;
using RAGKnowledgeAssistant.Infrastructure.Chat;
using RAGKnowledgeAssistant.Infrastructure.Documents;
using RAGKnowledgeAssistant.Infrastructure.Embeddings;
using RAGKnowledgeAssistant.Infrastructure.VectorStore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the OllamaEmbeddingService with HttpClient
builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(
    client =>
    {
        client.BaseAddress = new Uri("http://localhost:11434/");
        client.Timeout = TimeSpan.FromMinutes(2);
    });

// Register the InMemoryVectorStore as a singleton
builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();


builder.Services.AddSingleton<ChunkingService>();
builder.Services.AddSingleton<DocumentService>();

// Register the OllamaChatService with HttpClient
builder.Services.AddHttpClient<IChatService, OllamaChatService>(
    client =>
    {
        client.BaseAddress = new Uri("http://localhost:11434/");
        client.Timeout = TimeSpan.FromMinutes(3);
    });

builder.Services.AddScoped<RagService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
