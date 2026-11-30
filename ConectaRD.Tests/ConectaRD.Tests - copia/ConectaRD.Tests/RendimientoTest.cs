
using System.Diagnostics;
using ConectaRD.Web.Models;
using ConectaRD.Web.Observers;
using ConectaRD.Web.Services;
using Xunit.Abstractions;

namespace ConectaRD.Tests
{
    public class RendimientoTest
    {
        private readonly ITestOutputHelper _output;

        public RendimientoTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void SCambiarEstado_10000Veces_MideTiempoDeRespuesta()
        {
            // 1. Preparar el gestor y un suscriptor de prueba
            var gestor = new GestorSolicitudes();
            var suscriptor = new SuscriptorRendimiento();

            gestor.Suscribir(suscriptor);

            // 2. Crear una solicitud
            var solicitud = new Solicitud
            {
                Id = 100,
                NumeroSolicitud = "2026-001700",
                NombreTramite = "Acta de Nacimiento",
                Estado = "En proceso",
                Progreso = 70
            };

            // 3. Medir el tiempo de ejecución
            const int cantidadOperaciones = 10000;

            var cronometro = Stopwatch.StartNew();

            for (int i = 0; i < cantidadOperaciones; i++)
            {
                string nuevoEstado = i % 2 == 0
                    ? "Aprobado"
                    : "En proceso";

                gestor.CambiarEstado(solicitud, nuevoEstado);
            }

            cronometro.Stop();

            // 4. Calcular resultados
            double tiempoTotalMs = cronometro.Elapsed.TotalMilliseconds;

            double tiempoPromedioMs =
                tiempoTotalMs / cantidadOperaciones;

            // 5. Mostrar resultados
            _output.WriteLine("RESULTADOS DE RENDIMIENTO");
            _output.WriteLine(
                $"Operaciones ejecutadas: {cantidadOperaciones}");

            _output.WriteLine(
                $"Notificaciones recibidas: {suscriptor.TotalNotificaciones}");

            _output.WriteLine(
                $"Tiempo total: {tiempoTotalMs:F4} ms");

            _output.WriteLine(
                $"Tiempo promedio por operación: {tiempoPromedioMs:F6} ms");

            // 6. Comprobar que todas las operaciones notificaron
            Assert.Equal(
                cantidadOperaciones,
                suscriptor.TotalNotificaciones);
        }
    }

    // Suscriptor auxiliar que cuenta las notificaciones
    // sin imprimir miles de mensajes en la consola.
    public class SuscriptorRendimiento : ISuscriptor
    {
        public int TotalNotificaciones { get; private set; }

        public void Actualizar(Solicitud solicitud)
        {
            TotalNotificaciones++;
        }
    }
}
