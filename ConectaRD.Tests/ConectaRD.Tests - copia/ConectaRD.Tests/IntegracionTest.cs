
using System.Net;
using ConectaRD.Web.Models;
using ConectaRD.Web.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace ConectaRD.Tests
{
    public class IntegracionTest :
        IClassFixture<WebApplicationFactory<global::Program>>
    {
        private readonly WebApplicationFactory<global::Program> _factory;

        public IntegracionTest(
            WebApplicationFactory<global::Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Aplicacion_IniciaYNotificaALosSuscriptores()
        {
            // 1. Comprobar que la aplicación web responde
            using var cliente = _factory.CreateClient();

            var respuesta = await cliente.GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

            // 2. Crear un ámbito de servicios
            using var scope = _factory.Services.CreateScope();

            var gestor = scope.ServiceProvider
                .GetRequiredService<GestorSolicitudes>();

            // 3. Preparar una solicitud
            var solicitud = new Solicitud
            {
                Id = 10,
                NumeroSolicitud = "2026-001600",
                NombreTramite = "Acta de Nacimiento",
                Estado = "En proceso",
                Progreso = 70
            };

            // 4. Capturar los mensajes de los suscriptores
            var salidaOriginal = Console.Out;
            using var registro = new StringWriter();

            try
            {
                Console.SetOut(registro);

                gestor.CambiarEstado(solicitud, "Aprobado");
            }
            finally
            {
                Console.SetOut(salidaOriginal);
            }

            string mensajes = registro.ToString();

            // 5. Comprobar el cambio de estado
            Assert.Equal("Aprobado", solicitud.Estado);
            Assert.Equal(100, solicitud.Progreso);

            // 6. Comprobar que ambos suscriptores fueron notificados
            Assert.Contains(
                "Seguimiento actualizado: 2026-001600",
                mensajes);

            Assert.Contains(
                "NOTIFICACIÓN: La solicitud 2026-001600",
                mensajes);

            Assert.Contains("Aprobado", mensajes);
        }
    }
}
