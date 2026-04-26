using Aplicacion.Interfaces;
using Aplicacion.Servicios;
using Dominio.Configuracion;
using Dominio.Interfaces;
using Dominio.Interfaces.Repositorio;
using Infraestructura;
using Infraestructura.Repositorio;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var configuration = builder.Configuration;

builder.Services.AddOptions<SqlConfig>()
    .Bind(builder.Configuration.GetSection("SqlConfig"))
    .ValidateDataAnnotations() // Esto requiere los atributos [Required] en tu clase SqlConfig
    .ValidateOnStart();       // Esto hace que la app falle al dar "Run" si falta la config

builder.Services.AddScoped<IDistritoRepository, DistritoRepository>();
builder.Services.AddScoped<IProvinciaRepository, ProvinciaRepository>();
builder.Services.AddScoped<IPaisRepository, PaisRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUbicacionService, UbicacionService>();
builder.Services.AddScoped<IConexion, ConexionContext>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
