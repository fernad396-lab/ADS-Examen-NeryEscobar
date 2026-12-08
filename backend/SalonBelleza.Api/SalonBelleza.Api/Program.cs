using SalonBelleza.Api.Infrastructure;
using SalonBellezaDatos;
using SalonBelleza.Logica;
var builder = WebApplication.CreateBuilder(args);

// Capas del proyecto
builder.Services.AddDatos(builder.Configuration);
builder.Services.AddLogica();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// CORS: permite que cualquier frontend consuma la API
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddOpenApi();



var app = builder.Build();

// El middleware de excepciones va primero para atrapar errores de todo lo que sigue
app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("PermitirTodo");

app.UseAuthorization();

app.MapControllers();

app.Run();
