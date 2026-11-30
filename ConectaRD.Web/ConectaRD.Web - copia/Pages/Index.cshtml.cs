
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ConectaRD.Web.Models;
using ConectaRD.Web.Services;
using ConectaRD.Web.Observers;

namespace ConectaRD.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly GestorSolicitudes _gestor;
        private readonly IEnumerable<ISuscriptor> _suscriptores;

        private static readonly List<Solicitud> _solicitudes = new()
        {
            new Solicitud
            {
                Id = 1,
                NumeroSolicitud = "2026-001245",
                NombreTramite = "Acta de Nacimiento",
                Estado = "En proceso",
                Progreso = 70
            },
            new Solicitud
            {
                Id = 2,
                NumeroSolicitud = "2026-001190",
                NombreTramite = "Certificado de Buena Conducta",
                Estado = "Aprobado",
                Progreso = 100
            }
        };

        public List<Solicitud> Solicitudes { get; set; } = new();

        public IndexModel(
            GestorSolicitudes gestor,
            IEnumerable<ISuscriptor> suscriptores)
        {
            _gestor = gestor;
            _suscriptores = suscriptores;
        }

        private void RegistrarSuscriptores()
        {
            foreach (var suscriptor in _suscriptores)
            {
                _gestor.Suscribir(suscriptor);
            }
        }

        public void OnGet()
        {
            RegistrarSuscriptores();
            Solicitudes = _solicitudes;
        }

        public IActionResult OnPostCambiarEstado(int id, string nuevoEstado)
        {
            RegistrarSuscriptores();

            var solicitud = _solicitudes.FirstOrDefault(s => s.Id == id);

            if (solicitud == null)
            {
                return NotFound();
            }

            _gestor.CambiarEstado(solicitud, nuevoEstado);

            TempData["Mensaje"] =
                $"La solicitud {solicitud.NumeroSolicitud} ahora está: {solicitud.Estado}.";

            return RedirectToPage();
        }
    }
}
