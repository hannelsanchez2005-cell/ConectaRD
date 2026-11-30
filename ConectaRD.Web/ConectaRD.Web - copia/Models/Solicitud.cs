
namespace ConectaRD.Web.Models
{
    public class Solicitud
    {
        public int Id { get; set; }

        public string NumeroSolicitud { get; set; } = string.Empty;

        public string NombreTramite { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public int Progreso { get; set; }
    }
}
