using Microsoft.EntityFrameworkCore;
using TodoApp.API.DataServices;
using TodoApp.Application.Services;
using TodoApp.DTO.interfaces;
using TodoApp.Infrastructure.Data;
using TodoApp.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Registrar IHttpContextAccessor, necesario para acceder al HttpContext.
builder.Services.AddHttpContextAccessor();

// Configurar Entity Framework Core con SQLite
// Aquí la (API) usa 'Infrastructure' para saber qué clase es el DbContext.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Se inyecta los REPOSITORIOS (Infrastructure -> DTO Interface).
builder.Services.AddScoped<ITareasRepository, TareasRepository>();
builder.Services.AddScoped<ITipoEstadoRepository, TipoEstadoRepository>();
builder.Services.AddScoped<IHistorialCambiosRepository, HistorialCambiosRepository>();
builder.Services.AddScoped<IActividadesRepository, ActividadesRepository>();


//······································································
//Se inyecta el DataServices (de API) para que los Controllers puedan usarlos.
builder.Services.AddScoped<clsDataServices.iTareas, clsDataServices.clsTareas>();
builder.Services.AddScoped<clsDataServices.iTipoEstado, clsDataServices.clsTipoEstado>();
builder.Services.AddScoped<clsDataServices.iHistorialCambios, clsDataServices.clsHistorialCambios>();
builder.Services.AddScoped<clsDataServices.iActividades, clsDataServices.clsActividades>();


//······································································
// Se inyecta los SERVICIOS DE APLICACIÓN (Application -> DTO Interface)
builder.Services.AddScoped<ITareasService, TareasService>();
builder.Services.AddScoped<ITipoEstadoService, TipoEstadoService>();
builder.Services.AddScoped<IHistorialCambiosService, HistorialCambiosService>();
builder.Services.AddScoped<IActividadesService, ActividadesService>();

//······································································

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuración de la política de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirOrigenesEspecificos", policy =>
    {
        policy.AllowAnyOrigin()
            //policy.WithOrigins("https://localhost:7244")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


//········································································
var app = builder.Build();
//········································································


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<TodoApp.Infrastructure.Data.ApplicationDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al migrar la base de datos.");
    }
}


// Configurar el pipeline HTTP

app.UseCors("PermitirOrigenesEspecificos");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();