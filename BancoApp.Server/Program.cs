using BancoApp.Server.Models;
using Microsoft.EntityFrameworkCore;


public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configuración de EF Core con SQL Server
        builder.Services.AddDbContext<BancoContexto>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionBanco")));

        // Configuración de CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("PoliticaCORS", policy =>
            {
                policy.WithOrigins("http://localhost:54785")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseCors("PoliticaCORS");
        app.UseAuthorization();
        app.MapControllers();
        app.MapFallbackToFile("/index.html");

        app.Run();
    }
}
