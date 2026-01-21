
using DigitalizacionSostenibilidad.Data;
using DigitalizacionSostenibilidad.Repositories;
using DigitalizacionSostenibilidad.Services;
using Microsoft.EntityFrameworkCore;

namespace DigitalizacionSostenibilidad
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<DigitalizacionContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IIndicadorRepository, IndicadorRepository>();
            builder.Services.AddScoped<IndicadorService>();

            // Para arreglar el ERROR DEL CORS para poder hacer FETCH (Peticiones a la API, HTTP) desde otro dominio que no sea LOCALHOST
            // Esta es universal, permite que cualquier origen consuma la API (esto puede dar problemas de seguridad) HAY OTRA FORMA DE QUE SOLO SEA CON UN DOMINIO QUE QUEREMOS

            /*
             * permitir acceso solo desde un origen concreto

             * builder.Services.AddCors(options =>
{
    options.AddPolicy("ClienteWeb", policy =>
    {
        policy.WithOrigins("http://localhost:5500")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

             */

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Dev", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            //Permitimos el CORS
            app.UseCors("Dev");

            app.MapControllers();

            app.Run();
        }
    }
}
