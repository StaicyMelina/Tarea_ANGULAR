using Microsoft.EntityFrameworkCore;
using TARJETA_CREDITO_BE;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebapp",
        builder =>
        {
            builder.AllowAnyOrigin() // Permite cualquier origen (frontend)
                   .AllowAnyHeader()   // Permite cualquier cabecera (Headers)
                   .AllowAnyMethod();  // Permite cualquier método (GET, POST, PUT, DELETE)
        });
});

//agregacion de la cadena de conexion para la base de datos. NO SE USA STARTUP YA QUE SE ESTA USANDO UNA VERSION ACTUAL DE .NET
var connectionString =
    builder.Configuration.GetConnectionString("DevConnection")
        ?? throw new InvalidOperationException("Connection string"
        + "'DevConnection' not found.");

builder.Services.AddDbContext<APP_DB_CONTEXT>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowWebapp"); //Habilita el middleware cors

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
