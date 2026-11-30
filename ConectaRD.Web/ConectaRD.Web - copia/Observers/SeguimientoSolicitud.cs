
using ConectaRD.Web.Models;

namespace ConectaRD.Web.Observers
{
    public class SeguimientoSolicitud : ISuscriptor
    {
        public void Actualizar(Solicitud solicitud)
        {
            Console.WriteLine(
                $"Seguimiento actualizado: {solicitud.NumeroSolicitud} - " +
                $"Nuevo estado: {solicitud.Estado}"
            );
        }
    }
}
