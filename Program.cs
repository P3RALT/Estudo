using CadastroEstudanteApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// PACOTES ADICIOANDOS
// # Adiciona o provedor SQLite
// dotnet add package Microsoft.EntityFrameworkCore.
// # Adiciona as ferramentas de design para Migrations
// dotnet add package Microsoft.EntityFrameworkCore.Design
// #Documentacao API
// dotnet add package Swashbuckle.AspNetCore
// dotnet tool install --global dotnet-ef
// dotnet ef migrations add CriarMigration
// # 2. Aplica a migration e cria o arquivo .db
// dotnet ef database update


builder.Services.AddControllers();
builder.Services.AddOpenApi();
// Buildando o banco de dados
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=BancoEstudante.db"));
// Buildando o Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Minha Api Versão 1");
        c.RoutePrefix = string.Empty; // Define a raiz para acessar o Swagger UI (http://localhost:5000/)
    });
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
