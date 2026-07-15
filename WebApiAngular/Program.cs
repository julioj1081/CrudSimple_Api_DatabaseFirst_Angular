using Microsoft.EntityFrameworkCore;
using WebApiAngular.Models;
using WebApiAngular.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//Agregar
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Agregar service photos
builder.Services.AddScoped<PhotoServices>();


//Agregar cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("*", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<FotosCrudContext>(options =>
{
    options.UseSqlServer(connection);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

//Enable cors
app.UseCors("*");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Redireccionar la raíz a Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
