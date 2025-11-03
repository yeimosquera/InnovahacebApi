

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud
{
    public class UpdateSolicitudModel
    {
        public int IdSolicitud { get; set; }
        public string Titulo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public int IdUsuarioSolicitante { get; set; }
        public int IdEstado { get; set; }

    }
}
