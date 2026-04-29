using Microsoft.Data.Sqlite;
using ReembolsoExpress.Api.Extensions;
using ReembolsoExpress.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

CriarDatabase(builder);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();

static void CriarDatabase(WebApplicationBuilder builder)
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string não configurada.");

    using var conn = new SqliteConnection(connectionString);
    conn.Open();

    var createTableSql = """
        CREATE TABLE IF NOT EXISTS Despesas (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            NomeFuncionario TEXT NOT NULL,
            Tipo INTEGER NOT NULL,
            Valor REAL NOT NULL,
            Status TEXT NOT NULL,
            DataCriacao TEXT NOT NULL
        );
        """;

    using var cmd = new SqliteCommand(createTableSql, conn);
    cmd.ExecuteNonQuery();
}