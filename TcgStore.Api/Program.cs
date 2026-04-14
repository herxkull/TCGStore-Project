using Microsoft.EntityFrameworkCore;
using TcgStore.Api.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar la conexión a SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Agregar el servicio de Controladores
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirReact", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // <-- El puerto exacto de tu React
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();

    // Le decimos a la base de datos que se llene si está vacía
    DbSeeder.Seed(context);
}



// 3. Configurar el "Pipeline" (El orden en que la app procesa las peticiones)
app.UseHttpsRedirection();

// Permitir que React haga peticiones a esta API
app.UseCors("PermitirReact");
// ¡ESTA ES LA LÍNEA QUE TE FALTABA! Enciende las rutas de tu API
app.MapControllers();


app.Run();