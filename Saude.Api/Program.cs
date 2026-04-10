using Saude.Api.Rag;

var builder = WebApplication.CreateBuilder(args);

// 1. Adiciona o suporte a Controllers
builder.Services.AddControllers();

// 2. Swagger (Interface visual de testes)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Configura o CORS para o Vue.js (frontend desvinculado)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirVue",
        policy => policy.WithOrigins("http://localhost:5173")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// ========================================================
// 4. A NOSSA NOVA ARQUITETURA LIMPA (Adeus Semantic Kernel)
// ========================================================

// Habilita o uso de requisições web (HttpClient)
builder.Services.AddHttpClient();

// Injeta o RAG
builder.Services.AddSingleton<BaseDeConhecimentoService>();

// Injeta os Agentes Especialistas
builder.Services.AddTransient<Saude.Api.Services.AgenteClinico>();
builder.Services.AddTransient<Saude.Api.Services.AgenteNutricionista>();
builder.Services.AddTransient<Saude.Api.Services.AgenteTreinador>(); 
builder.Services.AddTransient<Saude.Api.Services.AgentePsicologo>();
builder.Services.AddTransient<Saude.Api.Services.AgenteEspecialistaSono>();

// Injeta o Orquestrador
builder.Services.AddTransient<Saude.Api.Services.OrquestradorSaude>();


// ========================================================

var app = builder.Build();

// 5. Ativa a tela do Swagger no modo de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 6. Ativa o CORS e mapeia as rotas dos Controllers
app.UseCors("PermitirVue");
app.MapControllers();

app.Run();