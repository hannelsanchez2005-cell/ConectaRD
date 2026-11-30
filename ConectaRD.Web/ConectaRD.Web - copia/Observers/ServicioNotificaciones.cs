
using ConectaRD.Web.Models;

namespace ConectaRD.Web.Observers
{
    public class ServicioNotificaciones : ISuscriptor
    {
        public void Actualizar(Solicitud solicitud)
        {
            Console.WriteLine(
                $"NOTIFICACIÓN: La solicitud " +
                $"{solicitud.NumeroSolicitud} cambió su estado a " +
                $"{solicitud.Estado}."
            );
        }
    }
}
