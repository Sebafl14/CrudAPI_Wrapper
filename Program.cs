using Microsoft.EntityFrameworkCore;
using CrudAPI_Wrapper.Context;

var builder = WebApplication.CreateBuilder(args); // General: Crea una instancia de WebApplicationBuilder, que se utiliza para configurar y construir la aplicación web.
                                                  // WebApplication.CreateBuilder(...) es un metodo estatico de la clase WebApplication que crea y configura una nueva
                                                  // instancia de WebApplicationBuilder. Internamente construye objetos y configuraciones necesarias para levantar la app
                                                  // ASP:NET Core, como la configuracion de servicios, middleware, logging, etc. El resultado es un objeto builder que se
                                                  // puede usar para agregar servicios y configurar la app antes de construirla y ejecutarla.
                                                  // El parametro args se pasa para permitir la configuracion de la aplicacion a traves de argumentos de linea de comandos.

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ZONA DE ENTITY FRAMEWORK
builder.Services.AddDbContext<AppDbContext>(options =>  // Le decimos a .Net que vamos a usar una clase llamada AppDbContext para manejar la conexion a la base de datos y las operaciones con ella.
                                                        // AppDbContext es una clase personalizada que hereda de DbContext, y define las entidades y configuraciones para interactuar con la base de datos.
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSql"))   // El options... especifica el motor de base de datos a usar
);                                                                                  // a partir del builder... lo que hace es leer la cadena de conexion desde el archivo de configuracion (appsettings.json) usando la clave "CadenaSql".
                                                                                    // Esto permite que la aplicacion se conecte a una base de datos SQL Server utilizando la cadena de conexion proporcionada en el archivo de configuracion.

// Esto es el Contenedor De Inyeccion de Dependencias (loC container);
// AddScoped se crea una instancia nueva del servicio por cada peticion http; si entran 10 usuarios al mismo tiempo, se crean 10 instancias del servicio, una para cada usuario.
// Cuando la peticion se termina el servicio se destruye (libera memoria)
builder.Services.AddScoped<CrudAPI_Wrapper.Services.IMonchiPhotoService, CrudAPI_Wrapper.Services.MonchiPhotoService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers(); // Escanea el proyecto buscando clases que hereden de ControllerBase y tengan el atributo [ApiController],
                      // y mapea sus rutas para que puedan ser accedidas a traves de HTTP.

app.Run();

