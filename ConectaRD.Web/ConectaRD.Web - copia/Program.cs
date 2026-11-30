
var builder = WebApplication.CreateBuilder(args);

// Servicios de Razor Pages
builder.Services.AddRazorPages();

// Registro del gestor de solicitudes
builder.Services.AddScoped<ConectaRD.Web.Services.GestorSolicitudes>();

// Registro de los suscriptores del patrón Observer
builder.Services.AddScoped<
    ConectaRD.Web.Observers.ISuscriptor,
    ConectaRD.Web.Observers.SeguimientoSolicitud>();

builder.Services.AddScoped<
    ConectaRD.Web.Observers.ISuscriptor,
    ConectaRD.Web.Observers.ServicioNotificaciones>();

var app = builder.Build();

// Configuración del entorno
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();

// Permite que el proyecto de pruebas acceda a la aplicación
public partial class Program
{
}
