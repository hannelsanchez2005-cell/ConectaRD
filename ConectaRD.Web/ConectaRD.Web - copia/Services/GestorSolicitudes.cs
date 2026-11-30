
using ConectaRD.Web.Models;
using ConectaRD.Web.Observers;

namespace ConectaRD.Web.Services
{
    public class GestorSolicitudes
    {
        private readonly List<ISuscriptor> _suscriptores = new();

        // Constructor para las pruebas unitarias
        public GestorSolicitudes()
        {
        }

        // Constructor para recibir los suscriptores registrados en DI
        public GestorSolicitudes(IEnumerable<ISuscriptor> suscriptores)
        {
            foreach (var suscriptor in suscriptores)
            {
                Suscribir(suscriptor);
            }
        }

        public void Suscribir(ISuscriptor suscriptor)
        {
            if (!_suscriptores.Contains(suscriptor))
            {
                _suscriptores.Add(suscriptor);
            }
        }

        public void Desuscribir(ISuscriptor suscriptor)
        {
            _suscriptores.Remove(suscriptor);
        }

        public void CambiarEstado(Solicitud solicitud, string nuevoEstado)
        {
            int nuevoProgreso = nuevoEstado switch
            {
                "Pendiente" => 10,
                "En proceso" => 70,
                "Aprobado" => 100,
                "Rechazado" => 0,
                _ => throw new ArgumentException(
                    "El estado indicado no es válido.",
                    nameof(nuevoEstado))
            };

            solicitud.Estado = nuevoEstado;
            solicitud.Progreso = nuevoProgreso;

            Notificar(solicitud);
        }

        private void Notificar(Solicitud solicitud)
        {
            foreach (var suscriptor in _suscriptores)
            {
                suscriptor.Actualizar(solicitud);
            }
        }
    }
}
