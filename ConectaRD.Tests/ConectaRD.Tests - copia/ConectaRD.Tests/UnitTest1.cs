
using ConectaRD.Web.Models;
using ConectaRD.Web.Observers;
using ConectaRD.Web.Services;

namespace ConectaRD.Tests
{
    public class UnitTest1
    {
        // PRUEBA 1: Aprobado y notificación
        [Fact]
        public void CambiarEstado_Aprobado_ActualizaSolicitudYNotifica()
        {
            var gestor = new GestorSolicitudes();

            var solicitud = new Solicitud
            {
                Id = 1,
                NumeroSolicitud = "2026-001245",
                NombreTramite = "Acta de Nacimiento",
                Estado = "En proceso",
                Progreso = 70
            };

            var suscriptor = new SuscriptorPrueba();
            gestor.Suscribir(suscriptor);

            gestor.CambiarEstado(solicitud, "Aprobado");

            Assert.Equal("Aprobado", solicitud.Estado);
            Assert.Equal(100, solicitud.Progreso);
            Assert.True(suscriptor.FueNotificado);
            Assert.Equal("2026-001245", suscriptor.NumeroRecibido);
        }

        // PRUEBA 2: En proceso
        [Fact]
        public void CambiarEstado_EnProceso_ActualizaProgresoAl70()
        {
            var gestor = new GestorSolicitudes();

            var solicitud = new Solicitud
            {
                Id = 2,
                NumeroSolicitud = "2026-001190",
                NombreTramite = "Certificado de Buena Conducta",
                Estado = "Pendiente",
                Progreso = 10
            };

            gestor.CambiarEstado(solicitud, "En proceso");

            Assert.Equal("En proceso", solicitud.Estado);
            Assert.Equal(70, solicitud.Progreso);
        }

        // PRUEBA 3: Rechazado
        [Fact]
        public void CambiarEstado_Rechazado_ActualizaProgresoACero()
        {
            var gestor = new GestorSolicitudes();

            var solicitud = new Solicitud
            {
                Id = 3,
                NumeroSolicitud = "2026-001300",
                NombreTramite = "Acta de Nacimiento",
                Estado = "En proceso",
                Progreso = 70
            };

            gestor.CambiarEstado(solicitud, "Rechazado");

            Assert.Equal("Rechazado", solicitud.Estado);
            Assert.Equal(0, solicitud.Progreso);
        }

        // PRUEBA 4: Pendiente
        [Fact]
        public void CambiarEstado_Pendiente_ActualizaProgresoAl10()
        {
            var gestor = new GestorSolicitudes();

            var solicitud = new Solicitud
            {
                Id = 4,
                NumeroSolicitud = "2026-001400",
                NombreTramite = "Certificado de Buena Conducta",
                Estado = "En proceso",
                Progreso = 70
            };

            gestor.CambiarEstado(solicitud, "Pendiente");

            Assert.Equal("Pendiente", solicitud.Estado);
            Assert.Equal(10, solicitud.Progreso);
        }

        // PRUEBA 5: Rechazar estados inválidos
        [Fact]
        public void CambiarEstado_Invalido_LanzaExcepcionYSinNotificar()
        {
            var gestor = new GestorSolicitudes();

            var solicitud = new Solicitud
            {
                Id = 5,
                NumeroSolicitud = "2026-001500",
                NombreTramite = "Acta de Nacimiento",
                Estado = "En proceso",
                Progreso = 70
            };

            var suscriptor = new SuscriptorPrueba();
            gestor.Suscribir(suscriptor);

            Assert.Throws<ArgumentException>(() =>
                gestor.CambiarEstado(solicitud, "En revisión"));

            Assert.Equal("En proceso", solicitud.Estado);
            Assert.Equal(70, solicitud.Progreso);
            Assert.False(suscriptor.FueNotificado);
        }
    }

    // Suscriptor auxiliar para comprobar las notificaciones
    public class SuscriptorPrueba : ISuscriptor
    {
        public bool FueNotificado { get; private set; }

        public string NumeroRecibido { get; private set; } = "";

        public void Actualizar(Solicitud solicitud)
        {
            FueNotificado = true;
            NumeroRecibido = solicitud.NumeroSolicitud;
        }
    }
}
